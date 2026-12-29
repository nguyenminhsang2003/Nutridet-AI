using Microsoft.Extensions.Options;
using nutridet_ai_api.Configuration;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Services
{
    public class DebtEngineService : IDebtEngineService
    {
        private readonly DebtEngineOptions _options;

        public DebtEngineService(IOptions<DebtEngineOptions> options)
        {
            _options = options.Value;
            ValidateOptions(_options);
        }

        public Task<DebtEngineResultDto> CalculateAsync(OutputNutritionDto nutrition)
        {
            ArgumentNullException.ThrowIfNull(nutrition);
            nutrition.Validate();

            var sugar = nutrition.sugarG ?? 0m;
            var calories = nutrition.energyKcal ?? 0m;
            var sugarCubes = Math.Round(
                sugar / _options.SugarGramsPerCube,
                2,
                MidpointRounding.AwayFromZero);
            var workoutMinutes = Math.Round(
                sugar / _options.SugarGramsPerWorkoutMinute,
                2,
                MidpointRounding.AwayFromZero);

            // MVP score: bounded, deterministic and explicitly not a medical score.
            var score = Math.Clamp(
                Math.Round(
                    (sugarCubes * _options.SugarCubeScoreWeight) +
                    (calories / _options.CaloriesScoreDivisor),
                    2,
                    MidpointRounding.AwayFromZero),
                0m,
                _options.MaxHealthDamageScore);

            var level = score switch
            {
                _ when score < _options.MediumScoreThreshold => "low",
                _ when score < _options.HighScoreThreshold => "medium",
                _ => "high"
            };

            return Task.FromResult(new DebtEngineResultDto
            {
                RuleVersion = _options.RuleVersion,
                SugarCubes = sugarCubes,
                WorkoutMinutes = workoutMinutes,
                HealthDamageScore = score,
                FeedbackLevel = level
            });
        }

        private static void ValidateOptions(DebtEngineOptions options)
        {
            if (string.IsNullOrWhiteSpace(options.RuleVersion) ||
                options.SugarGramsPerCube <= 0 ||
                options.SugarGramsPerWorkoutMinute <= 0 ||
                options.SugarCubeScoreWeight < 0 ||
                options.CaloriesScoreDivisor <= 0 ||
                options.MaxHealthDamageScore <= 0 ||
                options.MediumScoreThreshold < 0 ||
                options.HighScoreThreshold <= options.MediumScoreThreshold)
            {
                throw new InvalidOperationException("DebtEngine configuration is invalid.");
            }
        }
    }
}
