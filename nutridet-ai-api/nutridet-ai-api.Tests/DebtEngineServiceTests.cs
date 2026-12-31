using Microsoft.Extensions.Options;
using nutridet_ai_api.Configuration;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Services;
using Xunit;

namespace nutridet_ai_api.Tests
{
    public class DebtEngineServiceTests
    {
        private static DebtEngineService CreateService(DebtEngineOptions? options = null)
        {
            return new DebtEngineService(Options.Create(options ?? new DebtEngineOptions()));
        }

        [Fact]
        public async Task Calculate_UsesDeterministicFormula_Medium()
        {
            var service = CreateService();
            var result = await service.CalculateAsync(new OutputNutritionDto
            {
                sugarG = 20m,
                energyKcal = 200m
            });

            // sugarCubes = 20/4 = 5 ; workout = 20/25 = 0.8
            // score = 5*5 + 200/100 = 27 ; level = medium (25 <= 27 < 60)
            Assert.Equal(5.00m, result.SugarCubes);
            Assert.Equal(0.80m, result.WorkoutMinutes);
            Assert.Equal(27.00m, result.HealthDamageScore);
            Assert.Equal("medium", result.FeedbackLevel);
            Assert.Equal("mvp-v1", result.RuleVersion);
        }

        [Fact]
        public async Task Calculate_Low_WhenScoreBelowMediumThreshold()
        {
            var service = CreateService();
            var result = await service.CalculateAsync(new OutputNutritionDto { sugarG = 4m, energyKcal = 100m });

            // score = 1*5 + 1 = 6 -> low
            Assert.Equal("low", result.FeedbackLevel);
        }

        [Fact]
        public async Task Calculate_High_WhenScoreAtOrAboveHighThreshold()
        {
            var service = CreateService();
            var result = await service.CalculateAsync(new OutputNutritionDto { sugarG = 50m, energyKcal = 500m });

            // score = 12.5*5 + 5 = 67.5 -> high
            Assert.Equal("high", result.FeedbackLevel);
        }

        [Fact]
        public async Task Calculate_ClampsScoreToMax()
        {
            var service = CreateService();
            var result = await service.CalculateAsync(new OutputNutritionDto { sugarG = 1000m, energyKcal = 100000m });

            Assert.Equal(100m, result.HealthDamageScore);
        }

        [Fact]
        public void Constructor_Throws_WhenThresholdsInverted()
        {
            var bad = new DebtEngineOptions { MediumScoreThreshold = 70m, HighScoreThreshold = 60m };
            Assert.Throws<InvalidOperationException>(() => CreateService(bad));
        }
    }
}
