using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Application
{
    // Stable, provider-neutral boundary for a future Agent runtime.
    // The Agent should call these use cases instead of repositories or EF directly.
    public interface IAgentToolBoundary
    {
        Task<HealthInvoiceDto> ScanFoodAsync(
            AgentScanFoodInput input,
            CancellationToken cancellationToken = default);
        Task<HealthInvoiceDto> ConfirmNutritionAsync(int scanImageId, NutritionConfirmationRequest request);
        Task<HealthInvoiceDetailDto?> GetHealthInvoiceAsync(int scanImageId);
        Task<DailyLedgerDto> GetDailyLedgerAsync(DateTime date);
        DebtEngineRuleDto GetDebtEngineRule();
        Task<PagedScanHistoryDto> GetScanHistoryAsync(AgentScanHistoryInput input);
    }

    public sealed class AgentScanFoodInput
    {
        public string ImageDataUrl { get; init; } = string.Empty;
    }

    public sealed class AgentScanHistoryInput
    {
        public DateTime? StartDate { get; init; }
        public DateTime? EndDate { get; init; }
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }
}
