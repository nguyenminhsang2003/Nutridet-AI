using Microsoft.EntityFrameworkCore;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Models;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Services
{
    public class LedgerService : ILedgerService
    {
        private readonly NutridetAiDbContext _context;
        private readonly IDebtEngineService _debtEngineService;
        private readonly IDebtEngineRuleService _debtEngineRuleService;

        public LedgerService(
            NutridetAiDbContext context,
            IDebtEngineService debtEngineService,
            IDebtEngineRuleService debtEngineRuleService)
        {
            _context = context;
            _debtEngineService = debtEngineService;
            _debtEngineRuleService = debtEngineRuleService;
        }

        public async Task<DailyLedgerDto> GetDailyAsync(int userId, DateTime date)
        {
            var day = date.Date;
            var nextDay = day.AddDays(1);

            var scans = await _context.ScanImages
                .AsNoTracking()
                .Where(scan =>
                    scan.UserId == userId &&
                    !scan.IsDelete &&
                    scan.OutputNutrition != null &&
                    scan.CreatedAt >= day &&
                    scan.CreatedAt < nextDay)
                .Include(scan => scan.OutputNutrition)
                .ThenInclude(nutrition => nutrition.OutputNutritionVisuals)
                .Include(scan => scan.OutputNutrition)
                .ThenInclude(nutrition => nutrition.OutputNutritionExcercises)
                .Include(scan => scan.OutputNutrition)
                .ThenInclude(nutrition => nutrition.DebtResult)
                .OrderByDescending(scan => scan.CreatedAt)
                .ToListAsync();

            var result = new DailyLedgerDto
            {
                Date = day,
                DebtRuleVersion = _debtEngineRuleService.GetCurrentRule().RuleVersion,
                ScanCount = scans.Count
            };

            foreach (var scan in scans)
            {
                if (scan.OutputNutrition == null)
                {
                    continue;
                }

                var nutrition = new OutputNutritionDto
                {
                    energyKcal = scan.OutputNutrition.EnergyKcal,
                    carbohydrateG = scan.OutputNutrition.CarbohydrateG,
                    sugarG = scan.OutputNutrition.SugarG,
                    proteinG = scan.OutputNutrition.ProteinG,
                    fatG = scan.OutputNutrition.FatG,
                    saturatedFatG = scan.OutputNutrition.SaturatedFatG,
                    fiberG = scan.OutputNutrition.FiberG,
                    sodiumMg = scan.OutputNutrition.SodiumMg,
                    cholesterolMg = scan.OutputNutrition.CholesterolMg
                };

                var debt = scan.OutputNutrition.DebtResult == null
                    ? await _debtEngineService.CalculateAsync(nutrition)
                    : new DebtEngineResultDto
                    {
                        RuleVersion = scan.OutputNutrition.DebtResult.RuleVersion,
                        SugarCubes = scan.OutputNutrition.DebtResult.SugarCubes,
                        WorkoutMinutes = scan.OutputNutrition.DebtResult.WorkoutMinutes,
                        HealthDamageScore = scan.OutputNutrition.DebtResult.HealthDamageScore,
                        FeedbackLevel = scan.OutputNutrition.DebtResult.FeedbackLevel
                    };

                result.TotalCalories += nutrition.energyKcal ?? 0m;
                result.TotalSugarGrams += nutrition.sugarG ?? 0m;
                result.TotalSugarCubes += debt.SugarCubes;
                result.TotalWorkoutMinutes += debt.WorkoutMinutes;
                result.TotalHealthDamageScore += debt.HealthDamageScore;

                result.Items.Add(new DailyLedgerItemDto
                {
                    ScanImageId = scan.ScanImageId,
                    CreatedAt = scan.CreatedAt,
                    DebtRuleVersion = debt.RuleVersion,
                    Nutrition = nutrition,
                    SugarCubes = debt.SugarCubes,
                    WorkoutMinutes = debt.WorkoutMinutes,
                    HealthDamageScore = debt.HealthDamageScore
                });
            }

            return result;
        }
    }
}
