using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Models;
using nutridet_ai_api.Application;
using nutridet_ai_api.Configuration;
using nutridet_ai_api.Infrastructure;
using nutridet_ai_api.Models;
using nutridet_ai_api.Repositories;
using nutridet_ai_api.Repositories.IRepositories;
using nutridet_ai_api.Services;
using nutridet_ai_api.Services.IService;
using System.Text;
using System.Threading.RateLimiting;
using nutridet_ai_api.Infrastructure.HealthChecks;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.Configure<DebtEngineOptions>(
    builder.Configuration.GetSection(DebtEngineOptions.SectionName));
builder.Services.Configure<ProviderOptions>(
    builder.Configuration.GetSection(ProviderOptions.GeminiSectionName));
builder.Services.Configure<StorageOptions>(
    builder.Configuration.GetSection(StorageOptions.SectionName));
builder.Services.Configure<CorsOptions>(
    builder.Configuration.GetSection(CorsOptions.SectionName));
builder.Services.Configure<TimeZoneOptions>(
    builder.Configuration.GetSection(TimeZoneOptions.SectionName));
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(ProviderOptions.JwtSectionName));
builder.Services.Configure<RateLimitOptions>(
    builder.Configuration.GetSection(RateLimitOptions.SectionName));

var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(defaultConnection))
{
    throw new InvalidOperationException("DefaultConnection is required.");
}

var debtEngineOptions = builder.Configuration
    .GetSection(DebtEngineOptions.SectionName)
    .Get<DebtEngineOptions>() ?? new DebtEngineOptions();
var providerOptions = builder.Configuration
    .GetSection(ProviderOptions.GeminiSectionName)
    .Get<ProviderOptions>() ?? new ProviderOptions();
var jwtOptions = builder.Configuration
    .GetSection(ProviderOptions.JwtSectionName)
    .Get<JwtOptions>() ?? new JwtOptions();
ConfigurationValidator.Validate(debtEngineOptions, providerOptions, jwtOptions);

builder.Services.AddDbContext<NutridetAiDbContext>(options =>
    options.UseNpgsql(defaultConnection));

// register Jwt
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.Events = new JwtBearerEvents
    {
        OnChallenge = ApiAuthenticationEvents.OnChallenge,
        OnForbidden = ApiAuthenticationEvents.OnForbidden
    };
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtOptions.Issuer,
        ValidAudience = jwtOptions.Audience,

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtOptions.Key))
    };
});

// Add "Bearer : token" into swagger
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Nhập token dạng: Bearer {your token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// Add services to the container.

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserContext, CurrentUserContext>();
builder.Services.AddScoped<IAuditLogger, AuditLogger>();
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiValidationFilter>();
});
builder.Services.Configure<ApiBehaviorOptions>(ApiBehaviorConfiguration.Configure);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddHttpClient("Gemini", client =>
{
    client.Timeout = TimeSpan.FromSeconds(60);
});

var rateLimitOptions = builder.Configuration
    .GetSection(RateLimitOptions.SectionName)
    .Get<RateLimitOptions>() ?? new RateLimitOptions();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Login: phân vùng theo IP, chống dò mật khẩu.
    options.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = rateLimitOptions.LoginPermitLimit,
                Window = TimeSpan.FromMinutes(rateLimitOptions.LoginWindowMinutes),
                QueueLimit = 0
            }));

    // Upload/scan: trần mỗi người mỗi ngày, phân vùng theo userId (fallback IP khi chưa có).
    options.AddPolicy("upload", httpContext =>
    {
        var partitionKey = httpContext.User.FindFirst("userId")?.Value
            ?? httpContext.Connection.RemoteIpAddress?.ToString()
            ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = rateLimitOptions.UploadPermitLimit,
                Window = TimeSpan.FromHours(rateLimitOptions.UploadWindowHours),
                QueueLimit = 0
            });
    });

    options.OnRejected = async (context, cancellationToken) =>
    {
        await ApiErrorResponseWriter.WriteAsync(
            context.HttpContext,
            StatusCodes.Status429TooManyRequests,
            "rate_limited",
            "Too many requests. Please slow down and try again later.");
    };
});

builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database")
    .AddCheck<ProviderConfigurationHealthCheck>("provider");

var corsOptions = builder.Configuration
    .GetSection(CorsOptions.SectionName)
    .Get<CorsOptions>() ?? new CorsOptions();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins(corsOptions.AllowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Register Repositories (Repositories Layer)
builder.Services.AddScoped<IScanImageRepository, ScanImageRepository>();
builder.Services.AddScoped<IOutputNutritionRepository, OutputNutritionRepository>();
builder.Services.AddScoped<INutritionVisualRuleReponsitory, NutritionVisualRuleReponsitory>();
builder.Services.AddScoped<IOutputNutritionVisualReponsitory, OutputNutritionVisualReponsitory>();
builder.Services.AddScoped<INutritionExcerciseRuleReponsitory, NutritionExcerciseRuleReponsitory>();
builder.Services.AddScoped<IOutputNutritionExcerciseReponsitory, OutputNutritionExcerciseReponsitory>();
builder.Services.AddScoped<IDebtResultRepository, DebtResultRepository>();
builder.Services.AddScoped<IUserReponsitory, UserReponsitory>();

// Register Services (Service Layer)
builder.Services.AddScoped<IScanImageService, ScanImageService>();
builder.Services.AddScoped<IAgentChatService, nutridet_ai_api.Agent.AgentChatService>();
builder.Services.AddScoped<IApplicationFacade, ApplicationFacade>();
builder.Services.AddScoped<IAgentToolBoundary, AgentToolBoundary>();
builder.Services.AddScoped<IGeminiService, GeminiService>();
builder.Services.AddScoped<IOutputNutritionVisualService, OutputNutritionVisualService>();
builder.Services.AddScoped<IOutputNutritionExcerciseService, OutputNutritionExcerciseService>();
builder.Services.AddScoped<IDebtEngineService, DebtEngineService>();
builder.Services.AddScoped<IDebtEngineRuleService, DebtEngineRuleService>();
builder.Services.AddScoped<ILedgerService, LedgerService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<LegacyPasswordMigrationService>();
builder.Services.AddScoped<AccountProvisioningService>();
builder.Services.AddScoped<IScanImageStorageService, ScanImageStorageService>();
builder.Services.AddSingleton<IClock, VietnamClock>();

var storageOptions = builder.Configuration
    .GetSection(StorageOptions.SectionName)
    .Get<StorageOptions>() ?? new StorageOptions();
var storageDirectory = Path.Combine(
    builder.Environment.ContentRootPath,
    storageOptions.ScanImageDirectory
        .Replace('/', Path.DirectorySeparatorChar)
        .TrimStart(Path.DirectorySeparatorChar));
Directory.CreateDirectory(storageDirectory);

var app = builder.Build();

app.UseStaticFiles();

if (args.Contains("--migrate-legacy-passwords", StringComparer.OrdinalIgnoreCase))
{
    using var migrationScope = app.Services.CreateScope();
    var migrationService = migrationScope.ServiceProvider.GetRequiredService<LegacyPasswordMigrationService>();
    var migratedCount = await migrationService.MigrateAsync();
    Console.WriteLine($"Migrated {migratedCount} legacy password(s) to PasswordHasher hashes.");
    return;
}

if (args.Contains("--create-user", StringComparer.OrdinalIgnoreCase))
{
    var email = GetArgumentValue(args, "--email");
    var password = GetArgumentValue(args, "--password");
    var name = GetArgumentValue(args, "--name");
    var role = GetArgumentValue(args, "--role");

    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
    {
        Console.Error.WriteLine("Usage: dotnet run -- --create-user --email <email> --password <password> [--name <name>] [--role <role>]");
        return;
    }

    using var createUserScope = app.Services.CreateScope();
    var provisioningService = createUserScope.ServiceProvider.GetRequiredService<AccountProvisioningService>();
    var createResult = await provisioningService.CreateUserAsync(email, password, name, role);
    Console.WriteLine(createResult.Message);
    return;
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngularApp");
app.UseMiddleware<ApiExceptionMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = HealthCheckResponseWriter.WriteAsync
});

app.Run();

static string? GetArgumentValue(string[] args, string name)
{
    var index = Array.FindIndex(args, arg => string.Equals(arg, name, StringComparison.OrdinalIgnoreCase));
    if (index < 0 || index + 1 >= args.Length)
    {
        return null;
    }

    return args[index + 1];
}

// Cho phép integration test (WebApplicationFactory<Program>) tham chiếu điểm vào.
public partial class Program { }
