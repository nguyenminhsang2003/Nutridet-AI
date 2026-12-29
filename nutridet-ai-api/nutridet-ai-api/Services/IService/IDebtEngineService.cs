using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Services.IService
{
    public interface IDebtEngineService
    {
        Task<DebtEngineResultDto> CalculateAsync(OutputNutritionDto nutrition);
    }
}
