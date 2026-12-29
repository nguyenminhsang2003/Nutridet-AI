using Microsoft.EntityFrameworkCore;
using nutridet_ai_api.Models;
using nutridet_ai_api.Repositories.IRepositories;

namespace nutridet_ai_api.Repositories
{
    public class DebtResultRepository : IDebtResultRepository
    {
        private readonly NutridetAiDbContext _context;

        public DebtResultRepository(NutridetAiDbContext context)
        {
            _context = context;
        }

        public async Task<DebtResult> SaveAsync(DebtResult result)
        {
            ArgumentNullException.ThrowIfNull(result);
            _context.DebtResults.Add(result);
            await _context.SaveChangesAsync();
            return result;
        }

        public async Task<DebtResult?> GetByOutputNutritionIdAsync(int outputNutritionId, int userId)
        {
            return await _context.DebtResults
                .AsNoTracking()
                .Include(result => result.OutputNutrition)
                .ThenInclude(nutrition => nutrition.ScanImage)
                .FirstOrDefaultAsync(result =>
                    result.OutputNutritionId == outputNutritionId &&
                    result.OutputNutrition.ScanImage.UserId == userId &&
                    !result.OutputNutrition.ScanImage.IsDelete);
        }
    }
}
