using nutridet_ai_api.Configuration;
using System.Text;

namespace nutridet_ai_api.Infrastructure
{
    public static class ConfigurationValidator
    {
        public static void Validate(
            DebtEngineOptions debtEngine,
            ProviderOptions provider,
            JwtOptions jwt)
        {
            if (string.IsNullOrWhiteSpace(provider.ApiKey) ||
                !Uri.TryCreate(provider.BaseUrl, UriKind.Absolute, out var providerUri) ||
                (providerUri.Scheme != "http" && providerUri.Scheme != "https") ||
                string.IsNullOrWhiteSpace(provider.Model))
            {
                throw new InvalidOperationException("Gemini configuration is invalid.");
            }

            if (string.IsNullOrWhiteSpace(jwt.Key) ||
                Encoding.UTF8.GetByteCount(jwt.Key) < 32 ||
                string.IsNullOrWhiteSpace(jwt.Issuer) ||
                string.IsNullOrWhiteSpace(jwt.Audience))
            {
                throw new InvalidOperationException("Jwt configuration is invalid.");
            }

            if (string.IsNullOrWhiteSpace(debtEngine.RuleVersion) ||
                debtEngine.SugarGramsPerCube <= 0 ||
                debtEngine.SugarGramsPerWorkoutMinute <= 0 ||
                debtEngine.CaloriesScoreDivisor <= 0 ||
                debtEngine.MaxHealthDamageScore <= 0 ||
                debtEngine.HighScoreThreshold <= debtEngine.MediumScoreThreshold)
            {
                throw new InvalidOperationException("DebtEngine configuration is invalid.");
            }
        }
    }
}
