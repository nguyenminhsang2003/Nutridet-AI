namespace nutridet_ai_api.Configuration
{
    public sealed class ProviderOptions
    {
        public const string GeminiSectionName = "Gemini";
        public const string JwtSectionName = "Jwt";

        public string ApiKey { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta";
        public string Model { get; set; } = "gemini-2.5-flash";
    }

    public sealed class JwtOptions
    {
        public string Key { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int ExpireMinutes { get; set; } = 120;
    }
}
