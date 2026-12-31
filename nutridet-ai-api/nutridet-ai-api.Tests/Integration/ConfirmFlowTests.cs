using System.Net;
using System.Text;
using Xunit;

namespace nutridet_ai_api.Tests.Integration
{
    public class ConfirmFlowTests : IntegrationTestBase
    {
        public ConfirmFlowTests(CustomWebApplicationFactory factory) : base(factory) { }

        private static StringContent ConfirmBody() => new(
            "{\"decision\":\"confirm\",\"nutrition\":{" +
            "\"basis\":\"per100\",\"basisUnit\":\"ml\",\"netVolumeMl\":330," +
            "\"consumedBasis\":\"wholePack\",\"energyKcal\":42,\"sugarG\":10.6}}",
            Encoding.UTF8, "application/json");

        // Mục kiểm tra 4.4 (confirm -> ledger) + 2.4 (không confirm lần hai).
        [SkippableFact]
        public async Task Confirm_Then_Ledger_Then_DoubleConfirmRejected()
        {
            Skip.IfNot(DbAvailable, "Đặt NUTRIDET_TEST_DB để chạy integration test.");

            var userId = await SeedUserAsync();
            var today = DateTime.Now;
            var scanId = await SeedNeedsConfirmationScanAsync(userId, today);
            var client = CreateAuthedClient(userId);

            var confirm = await client.PostAsync(
                $"/api/v1/scan-image/{scanId}/nutrition-confirmation", ConfirmBody());
            Assert.Equal(HttpStatusCode.OK, confirm.StatusCode);

            var ledger = await client.GetAsync(
                $"/api/v1/ledger/daily?date={today:yyyy-MM-dd}");
            Assert.Equal(HttpStatusCode.OK, ledger.StatusCode);
            Assert.Contains($"\"scanImageId\":{scanId}", await ledger.Content.ReadAsStringAsync());

            // Confirm lần hai: scan đã completed -> 422 scan_state_invalid.
            var second = await client.PostAsync(
                $"/api/v1/scan-image/{scanId}/nutrition-confirmation", ConfirmBody());
            Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
            Assert.Contains("scan_state_invalid", await second.Content.ReadAsStringAsync());
        }

        // Mục kiểm tra 2.5: reject rồi confirm lại -> bị từ chối.
        [SkippableFact]
        public async Task Reject_Then_Confirm_Rejected()
        {
            Skip.IfNot(DbAvailable, "Đặt NUTRIDET_TEST_DB để chạy integration test.");

            var userId = await SeedUserAsync();
            var scanId = await SeedNeedsConfirmationScanAsync(userId);
            var client = CreateAuthedClient(userId);

            var reject = await client.PostAsync(
                $"/api/v1/scan-image/{scanId}/nutrition-confirmation",
                new StringContent("{\"decision\":\"reject\"}", Encoding.UTF8, "application/json"));
            Assert.Equal(HttpStatusCode.OK, reject.StatusCode);
            Assert.Contains("rejected", await reject.Content.ReadAsStringAsync());

            var confirm = await client.PostAsync(
                $"/api/v1/scan-image/{scanId}/nutrition-confirmation", ConfirmBody());
            Assert.Equal(HttpStatusCode.UnprocessableEntity, confirm.StatusCode);
        }
    }
}
