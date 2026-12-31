using nutridet_ai_api.DTO;
using Xunit;

namespace nutridet_ai_api.Tests
{
    public class NutritionBasisValuesTests
    {
        [Theory]
        [InlineData("per100", "per100")]
        [InlineData("PER100G", "per100")]
        [InlineData("per 100", "per100")]
        [InlineData("perServing", "perServing")]
        [InlineData("whole package", "wholePack")]
        [InlineData("wholePack", "wholePack")]
        [InlineData("", "unknown")]
        [InlineData(null, "unknown")]
        [InlineData("gibberish", "unknown")]
        public void Normalize_MapsKnownVariants(string? input, string expected)
        {
            Assert.Equal(expected, NutritionBasisValues.Normalize(input));
        }

        [Theory]
        [InlineData("Grams", "g")]
        [InlineData("ML", "ml")]
        [InlineData("milliliters", "ml")]
        [InlineData("", "unknown")]
        [InlineData(null, "unknown")]
        public void NormalizeUnit_MapsKnownUnits(string? input, string expected)
        {
            Assert.Equal(expected, NutritionBasisValues.NormalizeUnit(input));
        }
    }
}
