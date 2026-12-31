using nutridet_ai_api.DTO;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Application
{
    public class ApplicationFacade : IApplicationFacade
    {
        private readonly IScanImageService _scanImageService;
        private readonly ILedgerService _ledgerService;
        private readonly IDebtEngineRuleService _debtEngineRuleService;

        public ApplicationFacade(
            IScanImageService scanImageService,
            ILedgerService ledgerService,
            IDebtEngineRuleService debtEngineRuleService)
        {
            _scanImageService = scanImageService;
            _ledgerService = ledgerService;
            _debtEngineRuleService = debtEngineRuleService;
        }

        public Task<HealthInvoiceDto> ScanFoodAsync(
            string imageDataUrl,
            int userId,
            CancellationToken cancellationToken = default,
            string? imageUrl = null)
        {
            return _scanImageService.ScanImageAsync(imageDataUrl, userId, cancellationToken, imageUrl);
        }

        public Task<HealthInvoiceDto> ConfirmNutritionAsync(int scanImageId, int userId, NutritionConfirmationRequest request)
        {
            return _scanImageService.ConfirmNutritionAsync(scanImageId, userId, request);
        }

        public Task<HealthInvoiceDto> RetryFailedScanAsync(int scanImageId, int userId, CancellationToken cancellationToken = default)
        {
            return _scanImageService.RetryFailedScanAsync(scanImageId, userId, cancellationToken);
        }

        public Task<HealthInvoiceDetailDto?> GetHealthInvoiceAsync(int scanImageId, int userId)
        {
            return _scanImageService.GetInvokeAsync(scanImageId, userId);
        }

        public Task<PagedScanHistoryDto> GetScanHistoryAsync(
            int userId,
            DateTime? startDate,
            DateTime? endDate,
            int? page,
            int? pageSize)
        {
            return _scanImageService.GetAllInvokeAsync(userId, startDate, endDate, page, pageSize);
        }

        public Task<DailyLedgerDto> GetDailyLedgerAsync(int userId, DateTime date)
        {
            return _ledgerService.GetDailyAsync(userId, date);
        }

        public DebtEngineRuleDto GetDebtEngineRule()
        {
            return _debtEngineRuleService.GetCurrentRule();
        }
    }
}
