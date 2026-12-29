using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Application
{
    public class AgentToolBoundary : IAgentToolBoundary
    {
        private readonly IApplicationFacade _applicationFacade;

        public AgentToolBoundary(IApplicationFacade applicationFacade)
        {
            _applicationFacade = applicationFacade;
        }

        public Task<HealthInvoiceDto> ScanFoodAsync(AgentScanFoodInput input, int userId)
        {
            ArgumentNullException.ThrowIfNull(input);
            if (string.IsNullOrWhiteSpace(input.ImageDataUrl))
            {
                throw new ArgumentException("ImageDataUrl is required.", nameof(input));
            }

            return _applicationFacade.ScanFoodAsync(input.ImageDataUrl, userId);
        }

        public Task<HealthInvoiceDto> ConfirmNutritionAsync(int scanImageId, NutritionConfirmationRequest request, int userId)
        {
            ArgumentNullException.ThrowIfNull(request);
            return _applicationFacade.ConfirmNutritionAsync(scanImageId, userId, request);
        }

        public Task<HealthInvoiceDetailDto?> GetHealthInvoiceAsync(int scanImageId, int userId)
        {
            return _applicationFacade.GetHealthInvoiceAsync(scanImageId, userId);
        }

        public Task<DailyLedgerDto> GetDailyLedgerAsync(DateTime date, int userId)
        {
            return _applicationFacade.GetDailyLedgerAsync(userId, date);
        }

        public DebtEngineRuleDto GetDebtEngineRule()
        {
            return _applicationFacade.GetDebtEngineRule();
        }

        public Task<PagedScanHistoryDto> GetScanHistoryAsync(AgentScanHistoryInput input, int userId)
        {
            ArgumentNullException.ThrowIfNull(input);
            return _applicationFacade.GetScanHistoryAsync(
                userId,
                input.StartDate,
                input.EndDate,
                input.Page,
                input.PageSize);
        }
    }
}
