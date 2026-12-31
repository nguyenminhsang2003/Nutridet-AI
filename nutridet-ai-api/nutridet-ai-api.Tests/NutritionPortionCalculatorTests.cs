using nutridet_ai_api.DTO;
using nutridet_ai_api.Services;
using Xunit;

namespace nutridet_ai_api.Tests
{
    public class NutritionPortionCalculatorTests
    {
        // Mục kiểm tra 1.1: lon 330 ml có nhãn per 100 ml -> tính theo cả lon.
        [Fact]
        public void WholePack_From_Per100ml_ScalesByNetVolume()
        {
            var dto = new OutputNutritionDto
            {
                basis = "per100",
                basisUnit = "ml",
                netVolumeMl = 330m,
                sugarG = 10.6m,
                energyKcal = 42m,
                consumedBasis = "wholePack"
            };

            Assert.False(NutritionPortionCalculator.NeedsPortionConfirmation(dto));

            var consumed = NutritionPortionCalculator.ToConsumedPortion(dto);

            Assert.Equal(3.3m, consumed.portionMultiplier);
            Assert.Equal(34.98m, consumed.sugarG);   // 10.6 * 3.3
            Assert.Equal(138.60m, consumed.energyKcal); // 42 * 3.3
            Assert.Equal(NutritionBasisValues.WholePack, consumed.basis);
            Assert.Equal(NutritionBasisValues.Per100, consumed.sourceBasis);
        }

        [Fact]
        public void KeepsConsumedBasis_NotForcedToWholePack_OnPartialPer100()
        {
            var dto = new OutputNutritionDto
            {
                basis = "per100",
                basisUnit = "ml",
                consumedBasis = "per100",
                consumedAmountMl = 200m,
                sugarG = 5m
            };

            var consumed = NutritionPortionCalculator.ToConsumedPortion(dto);

            Assert.Equal(2.0m, consumed.portionMultiplier);
            Assert.Equal(10m, consumed.sugarG);
            Assert.Equal(NutritionBasisValues.Per100, consumed.basis);
        }

        // Scan từ ảnh không tự suy ra phần đã dùng khi chưa biết cơ sở.
        [Fact]
        public void UnknownConsumedBasis_RequiresConfirmation()
        {
            var dto = new OutputNutritionDto
            {
                basis = "per100",
                basisUnit = "ml",
                netVolumeMl = 330m,
                sugarG = 10m,
                consumedBasis = "unknown"
            };

            Assert.True(NutritionPortionCalculator.NeedsPortionConfirmation(dto));
            Assert.Throws<ArgumentException>(() => NutritionPortionCalculator.ToConsumedPortion(dto));
        }

        [Fact]
        public void WholePack_Needs_PackageAmount_WhenMissing()
        {
            var dto = new OutputNutritionDto
            {
                basis = "per100",
                basisUnit = "ml",
                sugarG = 10m,
                consumedBasis = "wholePack"
                // không có netVolumeMl -> không quy đổi được -> phải xác nhận
            };

            Assert.True(NutritionPortionCalculator.NeedsPortionConfirmation(dto));
        }
    }
}
