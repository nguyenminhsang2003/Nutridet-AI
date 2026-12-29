using nutridet_ai_api.Models;

namespace nutridet_ai_api.Repositories.IRepositories
{
    public interface IDebtResultRepository
    {
        Task<DebtResult> SaveAsync(DebtResult result);
        Task<DebtResult?> GetByOutputNutritionIdAsync(int outputNutritionId, int userId);
    }
}
