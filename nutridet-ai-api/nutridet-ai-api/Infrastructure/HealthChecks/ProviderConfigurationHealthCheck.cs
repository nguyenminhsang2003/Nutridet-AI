using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using nutridet_ai_api.Configuration;

namespace nutridet_ai_api.Infrastructure.HealthChecks
{
    // Chỉ kiểm tra cấu hình provider có đủ không. Không gọi Gemini thật
    // để tránh tốn chi phí và hạn mức mỗi lần health check.
    public sealed class ProviderConfigurationHealthCheck : IHealthCheck
    {
        private readonly ProviderOptions _options;

        public ProviderConfigurationHealthCheck(IOptions<ProviderOptions> options)
        {
            _options = options.Value;
        }

        public Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            var configured =
                !string.IsNullOrWhiteSpace(_options.ApiKey) &&
                Uri.TryCreate(_options.BaseUrl, UriKind.Absolute, out _) &&
                !string.IsNullOrWhiteSpace(_options.Model);

            return Task.FromResult(configured
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy("Provider configuration is incomplete."));
        }
    }
}
