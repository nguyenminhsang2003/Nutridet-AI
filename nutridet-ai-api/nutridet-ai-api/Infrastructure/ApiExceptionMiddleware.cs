namespace nutridet_ai_api.Infrastructure
{
    public sealed class ApiExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiExceptionMiddleware> _logger;

        public ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ArgumentException ex)
            {
                await WriteErrorAsync(context, StatusCodes.Status400BadRequest, "invalid_argument", ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                await WriteErrorAsync(context, StatusCodes.Status404NotFound, "not_found", ex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                await WriteErrorAsync(
                    context,
                    StatusCodes.Status401Unauthorized,
                    "unauthorized",
                    "Authentication is required.");
            }
            catch (OperationCanceledException)
            {
                await WriteErrorAsync(
                    context,
                    499,
                    "request_canceled",
                    "The request was canceled.");
            }
            catch (ProviderException ex)
            {
                _logger.LogError(ex, "Provider failure for {Path} with code {Code}", context.Request.Path, ex.Code);
                await WriteErrorAsync(
                    context,
                    StatusCodes.Status502BadGateway,
                    ex.Code,
                    "Nutrition provider is temporarily unavailable.");
            }
            catch (DomainException ex)
            {
                await WriteErrorAsync(
                    context,
                    StatusCodes.Status422UnprocessableEntity,
                    ex.Code,
                    ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Unexpected invalid operation for {Path}", context.Request.Path);
                await WriteErrorAsync(
                    context,
                    StatusCodes.Status500InternalServerError,
                    "internal_error",
                    "An unexpected error occurred.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled API exception for {Path}", context.Request.Path);
                await WriteErrorAsync(context, StatusCodes.Status500InternalServerError, "internal_error", "An unexpected error occurred.");
            }
        }

        private static Task WriteErrorAsync(HttpContext context, int statusCode, string code, string message)
        {
            return ApiErrorResponseWriter.WriteAsync(context, statusCode, code, message);
        }
    }
}
