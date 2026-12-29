using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.Configure<DebtEngineOptions>(
    builder.Configuration.GetSection(DebtEngineOptions.SectionName));
builder.Services.Configure<ProviderOptions>(
    builder.Configuration.GetSection(ProviderOptions.GeminiSectionName));
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(ProviderOptions.JwtSectionName));

var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(defaultConnection))
{
    throw new InvalidOperationException("DefaultConnection is required.");
}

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
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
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

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiValidationFilter>();
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient("Gemini", client =>
{
    client.Timeout = TimeSpan.FromSeconds(60);
});
builder.Services.AddHttpClient();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:53935")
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


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngularApp");
app.UseMiddleware<ApiExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
