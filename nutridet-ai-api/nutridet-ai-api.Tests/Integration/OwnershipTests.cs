using System.Net;
using Xunit;

namespace nutridet_ai_api.Tests.Integration
{
    public class OwnershipTests : IntegrationTestBase
    {
        public OwnershipTests(CustomWebApplicationFactory factory) : base(factory) { }

        // Mục kiểm tra 4.3: user B không đọc được dữ liệu của user A.
        [SkippableFact]
        public async Task UserB_Cannot_Read_UserA_Invoice()
        {
            Skip.IfNot(DbAvailable, "Đặt NUTRIDET_TEST_DB để chạy integration test.");

            var userA = await SeedUserAsync();
            var userB = await SeedUserAsync();
            var scanA = await SeedNeedsConfirmationScanAsync(userA);

            var clientB = CreateAuthedClient(userB);
            var response = await clientB.GetAsync($"/api/v1/invoke/get-invoke?scanImageId={scanA}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [SkippableFact]
        public async Task History_Only_Returns_Own_Scans()
        {
            Skip.IfNot(DbAvailable, "Đặt NUTRIDET_TEST_DB để chạy integration test.");

            var userA = await SeedUserAsync();
            var userB = await SeedUserAsync();
            var scanA = await SeedNeedsConfirmationScanAsync(userA);

            var clientB = CreateAuthedClient(userB);
            var response = await clientB.GetAsync("/api/v1/invoke");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body = await response.Content.ReadAsStringAsync();
            Assert.DoesNotContain($"\"scanImageId\":{scanA}", body);
        }
    }
}
