using Microsoft.Extensions.Diagnostics.HealthChecks;
using nutridet_ai_api.Models;

namespace nutridet_ai_api.Infrastructure.HealthChecks
{
    public sealed class DatabaseHealthCheck : IHealthCheck
    {
        private readonly NutridetAiDbContext _context;

        public DatabaseHealthCheck(NutridetAiDbContext context)
        {
            _context = context;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var canConnect = await _context.Database.CanConnectAsync(cancellationToken);
                return canConnect
                    ? HealthCheckResult.Healthy()
                    : HealthCheckResult.Unhealthy("Database is not reachable.");
            }
            catch (Exception ex)
            {
                // Giữ chi tiết lỗi phía server; client chỉ thấy "unhealthy".
                return HealthCheckResult.Unhealthy("Database check failed.", ex);
            }
        }
    }
}
