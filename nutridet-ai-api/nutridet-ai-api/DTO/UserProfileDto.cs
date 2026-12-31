namespace nutridet_ai_api.DTO
{
    public sealed class UserProfileDto
    {
        public int UserId { get; init; }
        public string? Name { get; init; }
        public string? Role { get; init; }
    }
}
