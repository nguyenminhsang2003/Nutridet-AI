using Microsoft.EntityFrameworkCore;
using nutridet_ai_api.Models;
using nutridet_ai_api.Repositories.IRepositories;

namespace nutridet_ai_api.Repositories
{
    public class OutputNutritionExcerciseReponsitory : IOutputNutritionExcerciseReponsitory
    {
        private readonly NutridetAiDbContext _context;

        public OutputNutritionExcerciseReponsitory(NutridetAiDbContext context)
        {
            _context = context;
        }

        public async Task<bool> SetIsDoneAsync(int outputNutritionExcerciseId, int userId, bool isDone)
        {
            var exercise = await _context.OutputNutritionExcercises
                .Include(x => x.OutputNutrition)
                .ThenInclude(x => x.ScanImage)
                .FirstOrDefaultAsync(x =>
                    x.Id == outputNutritionExcerciseId &&
                    x.OutputNutrition.ScanImage.UserId == userId &&
                    !x.OutputNutrition.ScanImage.IsDelete);

            if (exercise == null)
            {
                return false;
            }

            exercise.IsDone = isDone;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<OutputNutritionExcercise> SaveOutputNutritionExcerciseAsync(OutputNutritionExcercise outputNutritionExcercise)
        {
            ArgumentNullException.ThrowIfNull(outputNutritionExcercise);
            _context.OutputNutritionExcercises.Add(outputNutritionExcercise);
            await _context.SaveChangesAsync();
            return outputNutritionExcercise;
        }
    }
}
