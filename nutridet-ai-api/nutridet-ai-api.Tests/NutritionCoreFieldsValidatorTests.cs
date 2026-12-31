using nutridet_ai_api.DTO;
using nutridet_ai_api.Services;
using Xunit;

namespace nutridet_ai_api.Tests
{
    public class NutritionCoreFieldsValidatorTests
    {
        [Fact]
        public void HasInputs_True_WhenEnergyAndSugarPresent()
        {
            var dto = new OutputNutritionDto { energyKcal = 100m, sugarG = 5m };
            Assert.True(NutritionCoreFieldsValidator.HasDebtEngineInputs(dto));
        }

        [Theory]
        [InlineData(null, 5.0)]
        [InlineData(100.0, null)]
        [InlineData(null, null)]
        public void EnsureInputs_Throws_WhenCoreFieldMissing(double? kcal, double? sugar)
        {
            var dto = new OutputNutritionDto
            {
                energyKcal = kcal is null ? null : (decimal)kcal.Value,
                sugarG = sugar is null ? null : (decimal)sugar.Value
            };
            Assert.Throws<ArgumentException>(() => NutritionCoreFieldsValidator.EnsureDebtEngineInputs(dto));
        }
    }
}
