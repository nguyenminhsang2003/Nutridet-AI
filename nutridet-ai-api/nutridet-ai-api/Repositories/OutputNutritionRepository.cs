using Microsoft.EntityFrameworkCore;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Models;
using nutridet_ai_api.Repositories.IRepositories;
using nutridet_ai_api.Services.IService;
using System.Text.Json;

namespace nutridet_ai_api.Repositories
{
    public class OutputNutritionRepository : IOutputNutritionRepository
    {
        private readonly NutridetAiDbContext _context;
        private readonly IClock _clock;

        public OutputNutritionRepository(NutridetAiDbContext context, IClock clock)
        {
            _context = context;
            _clock = clock;
        }

        public async Task<OutputNutrition?> GetAllOutputNutritionsAsync(int scanImageId)
        {
            return await _context.OutputNutritions.FirstOrDefaultAsync(o => o.ScanImageId == scanImageId);
        }

        public async Task<OutputNutrition> SaveOrUpdateOutputNutritionAsync(int scanImageId, int userId, string? aiResult)
        {
            var nutrition = DeserializeNutrition(aiResult, "Nutrition result");
            var ownsScan = await _context.ScanImages.AnyAsync(s =>
                s.ScanImageId == scanImageId && s.UserId == userId && !s.IsDelete);
            if (!ownsScan)
            {
                throw new KeyNotFoundException("Scan image was not found for the current user.");
            }

            var outputNutrition = await _context.OutputNutritions
                .FirstOrDefaultAsync(o => o.ScanImageId == scanImageId);
            if (outputNutrition == null)
            {
                outputNutrition = new OutputNutrition { ScanImageId = scanImageId };
                _context.OutputNutritions.Add(outputNutrition);
            }

            ApplyNutrition(outputNutrition, nutrition);
            await _context.SaveChangesAsync();
            return outputNutrition;
        }

        public async Task<OutputNutrition> SaveOutputNutritionAsync(int scanImageId, string? aiResult)
        {
            var nutrition = DeserializeNutrition(aiResult, "AI result");
            var outputNutrition = new OutputNutrition
            {
                ScanImageId = scanImageId,
                CreatedAt = _clock.Now
            };
            ApplyNutrition(outputNutrition, nutrition);

            _context.OutputNutritions.Add(outputNutrition);
            await _context.SaveChangesAsync();
            return outputNutrition;
        }

        public async Task<OutputNutrition?> GetOutputNutritionsByIdAsync(int outputNutritionId, int userId)
        {
            return await _context.OutputNutritions
                .Include(o => o.ScanImage)
                .Include(o => o.OutputNutritionExcercises)
                .Include(o => o.OutputNutritionVisuals)
                .FirstOrDefaultAsync(o =>
                    o.OutputNutritionId == outputNutritionId &&
                    o.ScanImage.UserId == userId &&
                    !o.ScanImage.IsDelete);
        }

        private static OutputNutritionDto DeserializeNutrition(string? aiResult, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(aiResult))
            {
                throw new ArgumentException($"{fieldName} is required.", nameof(aiResult));
            }

            try
            {
                var nutrition = JsonSerializer.Deserialize<OutputNutritionDto>(aiResult);
                if (nutrition == null)
                {
                    throw new ArgumentException($"{fieldName} is empty.", nameof(aiResult));
                }

                nutrition.NormalizeBasis();
                nutrition.Validate();
                return nutrition;
            }
            catch (JsonException ex)
            {
                throw new ArgumentException($"{fieldName} is not valid JSON.", nameof(aiResult), ex);
            }
        }

        private static void ApplyNutrition(OutputNutrition outputNutrition, OutputNutritionDto nutrition)
        {
            outputNutrition.EnergyKcal = nutrition.energyKcal;
            outputNutrition.CarbohydrateG = nutrition.carbohydrateG;
            outputNutrition.SugarG = nutrition.sugarG;
            outputNutrition.ProteinG = nutrition.proteinG;
            outputNutrition.FatG = nutrition.fatG;
            outputNutrition.SaturatedFatG = nutrition.saturatedFatG;
            outputNutrition.FiberG = nutrition.fiberG;
            outputNutrition.SodiumMg = nutrition.sodiumMg;
            outputNutrition.CholesterolMg = nutrition.cholesterolMg;
        }
    }
}

