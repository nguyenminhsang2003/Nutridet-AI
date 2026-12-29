namespace nutridet_ai_api.DTO
{
    public sealed class ApiErrorResponse
    {
        public string Code { get; init; } = "request_failed";
        public string Message { get; init; } = "Request failed.";
        public string TraceId { get; init; } = string.Empty;
        public object? Details { get; init; }
    }
}
