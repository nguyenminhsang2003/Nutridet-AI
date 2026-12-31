using nutridet_ai_api.Configuration;
using nutridet_ai_api.Infrastructure;
using Xunit;

namespace nutridet_ai_api.Tests
{
    public class ConfigurationValidatorTests
    {
        private static DebtEngineOptions ValidDebt() => new();
        private static ProviderOptions ValidProvider() => new()
        {
            ApiKey = "test-key",
            BaseUrl = "https://example.com/v1",
            Model = "gemini-test"
        };
        private static JwtOptions ValidJwt() => new()
        {
            Key = new string('k', 32),
            Issuer = "nutridet",
            Audience = "nutridet-web"
        };

        [Fact]
        public void Validate_Passes_ForValidConfiguration()
        {
            ConfigurationValidator.Validate(ValidDebt(), ValidProvider(), ValidJwt());
        }

        [Fact]
        public void Validate_Throws_WhenJwtKeyTooShort()
        {
            var jwt = ValidJwt();
            jwt.Key = new string('k', 10); // < 32 bytes
            Assert.Throws<InvalidOperationException>(
                () => ConfigurationValidator.Validate(ValidDebt(), ValidProvider(), jwt));
        }

        [Fact]
        public void Validate_Throws_WhenProviderApiKeyMissing()
        {
            var provider = ValidProvider();
            provider.ApiKey = "";
            Assert.Throws<InvalidOperationException>(
                () => ConfigurationValidator.Validate(ValidDebt(), provider, ValidJwt()));
        }

        [Fact]
        public void Validate_Throws_WhenDebtThresholdsInverted()
        {
            var debt = ValidDebt();
            debt.MediumScoreThreshold = 80m;
            debt.HighScoreThreshold = 60m;
            Assert.Throws<InvalidOperationException>(
                () => ConfigurationValidator.Validate(debt, ValidProvider(), ValidJwt()));
        }
    }
}
