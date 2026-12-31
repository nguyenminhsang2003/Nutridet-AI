using System.Text.Json;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace nutridet_ai_api.Infrastructure.HealthChecks
{
    public static class HealthCheckResponseWriter
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public static Task WriteAsync(HttpContext context, HealthReport report)
        {
            context.Response.ContentType = "application/json";

            // Chỉ trả tên và trạng thái từng check, không kèm exception/chi tiết nội bộ.
            var payload = new
            {
                status = report.Status.ToString(),
                checks = report.Entries.Select(entry => new
                {
                    name = entry.Key,
                    status = entry.Value.Status.ToString()
                })
            };

            return context.Response.WriteAsJsonAsync(payload, JsonOptions);
        }
    }
}
