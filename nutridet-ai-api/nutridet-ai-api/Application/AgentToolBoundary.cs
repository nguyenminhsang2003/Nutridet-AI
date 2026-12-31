using nutridet_ai_api.DTO;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Application
{
    public class AgentToolBoundary : IAgentToolBoundary
    {
        private readonly IApplicationFacade _applicationFacade;
        private readonly ICurrentUserContext _currentUserContext;

        public AgentToolBoundary(
            IApplicationFacade applicationFacade,
            ICurrentUserContext currentUserContext)
        {
            _applicationFacade = applicationFacade;
            _currentUserContext = currentUserContext;
        }

        public Task<HealthInvoiceDto> ScanFoodAsync(
            AgentScanFoodInput input,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(input);
            if (string.IsNullOrWhiteSpace(input.ImageDataUrl))
            {
                throw new ArgumentException("ImageDataUrl is required.", nameof(input));
            }

            return _applicationFacade.ScanFoodAsync(
                input.ImageDataUrl,
                _currentUserContext.UserId,
                cancellationToken);
        }

        public Task<HealthInvoiceDto> ConfirmNutritionAsync(int scanImageId, NutritionConfirmationRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);
            return _applicationFacade.ConfirmNutritionAsync(scanImageId, _currentUserContext.UserId, request);
        }

        public Task<HealthInvoiceDetailDto?> GetHealthInvoiceAsync(int scanImageId)
        {
            return _applicationFacade.GetHealthInvoiceAsync(scanImageId, _currentUserContext.UserId);
        }

        public Task<DailyLedgerDto> GetDailyLedgerAsync(DateTime date)
        {
            return _applicationFacade.GetDailyLedgerAsync(_currentUserContext.UserId, date);
        }

        public DebtEngineRuleDto GetDebtEngineRule()
        {
            return _applicationFacade.GetDebtEngineRule();
        }

        public Task<PagedScanHistoryDto> GetScanHistoryAsync(AgentScanHistoryInput input)
        {
            ArgumentNullException.ThrowIfNull(input);
            return _applicationFacade.GetScanHistoryAsync(
                _currentUserContext.UserId,
                input.StartDate,
                input.EndDate,
                input.Page,
                input.PageSize);
        }
    }
}
