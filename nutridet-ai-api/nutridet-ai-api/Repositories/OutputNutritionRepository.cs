using Microsoft.EntityFrameworkCore;
using nutridet_ai_api.Models;
using nutridet_ai_api.Repositories.IRepositories;
using System.Text.Json;
using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Repositories
{
    public class OutputNutritionRepository : IOutputNutritionRepository
    {
        private readonly NutridetAiDbContext _context;

        public OutputNutritionRepository(NutridetAiDbContext context)
        {
            _context = context;
        }

        public async Task<OutputNutrition> GetAllOutputNutritionsAsync(int scanImageId)
        {
            return await _context.OutputNutritions.FirstOrDefaultAsync(o => o.ScanImageId == scanImageId);
        }

        public async Task<OutputNutrition> SaveOrUpdateOutputNutritionAsync(int scanImageId, int userId, string? aiResult)
        {
            if (string.IsNullOrWhiteSpace(aiResult))
            {
                throw new ArgumentException("Nutrition result is required.", nameof(aiResult));
            }

            var ownsScan = await _context.ScanImages.AnyAsync(s =>
                s.ScanImageId == scanImageId &&
                s.UserId == userId &&
                !s.IsDelete);
            if (!ownsScan)
            {
                throw new KeyNotFoundException("Scan image was not found for the current user.");
            }

            var nutrition = JsonSerializer.Deserialize<OutputNutritionDto>(aiResult);
            if (nutrition == null)
            {
                throw new InvalidOperationException("Nutrition result is empty.");
            }

            nutrition.Validate();
            var outputNutrition = await _context.OutputNutritions
                .FirstOrDefaultAsync(o => o.ScanImageId == scanImageId);

            if (outputNutrition == null)
            {
                outputNutrition = new OutputNutrition { ScanImageId = scanImageId };
                _context.OutputNutritions.Add(outputNutrition);
            }

            outputNutrition.EnergyKcal = nutrition.energyKcal;
            outputNutrition.CarbohydrateG = nutrition.carbohydrateG;
            outputNutrition.SugarG = nutrition.sugarG;
            outputNutrition.ProteinG = nutrition.proteinG;
            outputNutrition.FatG = nutrition.fatG;
            outputNutrition.SaturatedFatG = nutrition.saturatedFatG;
            outputNutrition.FiberG = nutrition.fiberG;
            outputNutrition.SodiumMg = nutrition.sodiumMg;
            outputNutrition.CholesterolMg = nutrition.cholesterolMg;
            await _context.SaveChangesAsync();
            return outputNutrition;
        }

        public async Task<OutputNutrition> SaveOutputNutritionAsync(int scanImageId, string? aiResult)
        {
            if (string.IsNullOrEmpty(aiResult))
                throw new Exception("AI result is null");

            OutputNutritionDto? nutrition;
            try
            {
                nutrition = JsonSerializer.Deserialize<OutputNutritionDto>(aiResult);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException("AI returned invalid nutrition JSON.", ex);
            }

            if (nutrition == null)
            {
                throw new InvalidOperationException("AI returned an empty nutrition result.");
            }

            nutrition.Validate();
            var outputNutrition = new OutputNutrition
            {
                ScanImageId = scanImageId,
                EnergyKcal = nutrition?.energyKcal,
                CarbohydrateG = nutrition?.carbohydrateG,
                SugarG = nutrition?.sugarG,
                ProteinG = nutrition?.proteinG,
                FatG = nutrition?.fatG,
                SaturatedFatG = nutrition?.saturatedFatG,
                FiberG = nutrition?.fiberG,
                SodiumMg = nutrition?.sodiumMg,
                CholesterolMg = nutrition?.cholesterolMg,
                CreatedAt = DateTime.Now
            };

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
    }
}

