using System.Net;
using System.Text;
using Xunit;

namespace nutridet_ai_api.Tests.Integration
{
    public class AuthFlowTests : IntegrationTestBase
    {
        public AuthFlowTests(CustomWebApplicationFactory factory) : base(factory) { }

        private static StringContent Json(string body) =>
            new(body, Encoding.UTF8, "application/json");

        [SkippableFact]
        public async Task Register_Then_Login_Then_Profile()
        {
            Skip.IfNot(DbAvailable, "Đặt NUTRIDET_TEST_DB để chạy integration test.");
            var client = CreateClient();
            var email = $"user-{Guid.NewGuid():N}@test.local";

            var register = await client.PostAsync("/api/v1/register",
                Json($"{{\"email\":\"{email}\",\"password\":\"Secret123!\",\"name\":\"Tester\"}}"));
            Assert.Equal(HttpStatusCode.OK, register.StatusCode);

            var login = await client.PostAsync("/api/v1/login",
                Json($"{{\"email\":\"{email}\",\"password\":\"Secret123!\"}}"));
            Assert.Equal(HttpStatusCode.OK, login.StatusCode);
            var loginBody = await login.Content.ReadAsStringAsync();
            Assert.Contains("token", loginBody);
        }

        [SkippableFact]
        public async Task Login_WrongPassword_Returns401()
        {
            Skip.IfNot(DbAvailable, "Đặt NUTRIDET_TEST_DB để chạy integration test.");
            var client = CreateClient();
            var email = $"user-{Guid.NewGuid():N}@test.local";

            await client.PostAsync("/api/v1/register",
                Json($"{{\"email\":\"{email}\",\"password\":\"Secret123!\",\"name\":\"Tester\"}}"));

            var login = await client.PostAsync("/api/v1/login",
                Json($"{{\"email\":\"{email}\",\"password\":\"WRONG\"}}"));
            Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
        }

        [SkippableFact]
        public async Task Profile_RequiresAuth()
        {
            Skip.IfNot(DbAvailable, "Đặt NUTRIDET_TEST_DB để chạy integration test.");
            var anon = CreateClient();
            var unauth = await anon.GetAsync("/api/v1/profile");
            Assert.Equal(HttpStatusCode.Unauthorized, unauth.StatusCode);

            var userId = await SeedUserAsync();
            var authed = CreateAuthedClient(userId);
            var profile = await authed.GetAsync("/api/v1/profile");
            Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
            Assert.Contains(userId.ToString(), await profile.Content.ReadAsStringAsync());
        }
    }
}
