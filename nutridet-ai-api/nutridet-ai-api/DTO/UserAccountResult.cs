namespace nutridet_ai_api.DTO
{
    public sealed class UserAccountResult
    {
        public bool Result { get; init; }
        public int UserId { get; init; }
        public string Code { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
    }
}
