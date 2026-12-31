using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using nutridet_ai_api.Models;

namespace nutridet_ai_api.Tests.Integration
{
    // Dựng API thật cho integration test. Chỉ chạy khi biến môi trường
    // NUTRIDET_TEST_DB trỏ tới một database PostgreSQL DÀNH RIÊNG cho test
    // (migration sẽ chạy trên đó). Không đặt biến này thì các test tích hợp tự bỏ qua (skip).
    public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private static readonly object MigrationLock = new();
        private static bool _migrated;

        public string? TestConnectionString { get; } =
            Environment.GetEnvironmentVariable("NUTRIDET_TEST_DB");

        public bool DbConfigured => !string.IsNullOrWhiteSpace(TestConnectionString);

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureAppConfiguration((_, config) =>
            {
                var settings = new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = TestConnectionString,
                    ["Jwt:Key"] = "integration-test-signing-key-should-be-32bytes",
                    ["Jwt:Issuer"] = "nutridet-tests",
                    ["Jwt:Audience"] = "nutridet-tests",
                    ["Jwt:ExpireMinutes"] = "120",
                    ["Gemini:ApiKey"] = "test-key",
                    ["Gemini:BaseUrl"] = "https://example.com/v1",
                    ["Gemini:Model"] = "gemini-test",
                    ["Cors:AllowedOrigins:0"] = "http://localhost",
                    // Nới rate limit để test luồng không bị chặn; rate limit kiểm tra tay (mục 4.6).
                    ["RateLimit:LoginPermitLimit"] = "100000",
                    ["RateLimit:UploadPermitLimit"] = "100000"
                };
                config.AddInMemoryCollection(settings);
            });

            // Chốt chắc DbContext trỏ đúng DB test, không phụ thuộc thứ tự nguồn cấu hình.
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<NutridetAiDbContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<NutridetAiDbContext>(options =>
                    options.UseNpgsql(TestConnectionString));
            });
        }

        public void EnsureDatabase()
        {
            lock (MigrationLock)
            {
                if (_migrated)
                {
                    return;
                }

                using var scope = Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<NutridetAiDbContext>();
                db.Database.Migrate();
                _migrated = true;
            }
        }
    }
}
