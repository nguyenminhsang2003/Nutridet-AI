using System.Diagnostics;

namespace nutridet_ai_api.Infrastructure
{
    // Log có cấu trúc cho mỗi request: method, path, status, thời gian, traceId, userId.
    // Không log body hay header nhạy cảm.
    public sealed class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();
                _logger.LogInformation(
                    "HTTP {Method} {Path} -> {StatusCode} in {ElapsedMs}ms trace={TraceId} userId={UserId}",
                    context.Request.Method,
                    context.Request.Path.Value,
                    context.Response.StatusCode,
                    stopwatch.ElapsedMilliseconds,
                    context.TraceIdentifier,
                    context.User.FindFirst("userId")?.Value);
            }
        }
    }
}
