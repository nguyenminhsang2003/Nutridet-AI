using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using nutridet_ai_api.Models;
using nutridet_ai_api.Services.IService;
using Xunit;

namespace nutridet_ai_api.Tests.Integration
{
    [Collection("integration")]
    public abstract class IntegrationTestBase : IClassFixture<CustomWebApplicationFactory>
    {
        protected readonly CustomWebApplicationFactory Factory;

        protected IntegrationTestBase(CustomWebApplicationFactory factory)
        {
            Factory = factory;
            if (factory.DbConfigured)
            {
                factory.EnsureDatabase();
            }
        }

        protected bool DbAvailable => Factory.DbConfigured;

        protected HttpClient CreateClient() => Factory.CreateClient();

        protected HttpClient CreateAuthedClient(int userId, string role = "user")
        {
            var client = Factory.CreateClient();
            using var scope = Factory.Services.CreateScope();
            var jwt = scope.ServiceProvider.GetRequiredService<IJwtService>();
            var token = jwt.GenerateToken(userId, role);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        protected async Task<int> SeedUserAsync(string? role = "user")
        {
            using var scope = Factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<NutridetAiDbContext>();
            var user = new User
            {
                Email = $"seed-{Guid.NewGuid():N}@test.local",
                Password = "x", // không dùng để đăng nhập trong test này (dùng JWT trực tiếp)
                Name = "Seed User",
                Role = role,
                CreatedAt = DateTime.Now
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();
            return user.UserId;
        }

        protected async Task<int> SeedNeedsConfirmationScanAsync(int userId, DateTime? createdAt = null)
        {
            using var scope = Factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<NutridetAiDbContext>();
            var scan = new ScanImage
            {
                UserId = userId,
                Status = ScanStatuses.NeedsConfirmation,
                CreatedAt = createdAt ?? DateTime.Now,
                IsDelete = false
            };
            db.ScanImages.Add(scan);
            await db.SaveChangesAsync();
            return scan.ScanImageId;
        }
    }

    [CollectionDefinition("integration", DisableParallelization = true)]
    public sealed class IntegrationCollection
    {
    }
}
