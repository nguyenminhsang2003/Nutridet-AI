using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Application
{
    public interface IApplicationFacade
    {
        Task<HealthInvoiceDto> ScanFoodAsync(
            string imageDataUrl,
            int userId,
            CancellationToken cancellationToken = default,
            string? imageUrl = null);
        Task<HealthInvoiceDto> ConfirmNutritionAsync(int scanImageId, int userId, NutritionConfirmationRequest request);
        Task<HealthInvoiceDto> RetryFailedScanAsync(int scanImageId, int userId, CancellationToken cancellationToken = default);
        Task<HealthInvoiceDetailDto?> GetHealthInvoiceAsync(int scanImageId, int userId);
        Task<PagedScanHistoryDto> GetScanHistoryAsync(
            int userId,
            DateTime? startDate,
            DateTime? endDate,
            int? page,
            int? pageSize);
        Task<DailyLedgerDto> GetDailyLedgerAsync(int userId, DateTime date);
        DebtEngineRuleDto GetDebtEngineRule();
    }
}
