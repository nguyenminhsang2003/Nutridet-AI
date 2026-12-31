namespace nutridet_ai_api.Configuration
{
    public sealed class RateLimitOptions
    {
        public const string SectionName = "RateLimit";

        // Login: chống brute-force, phân vùng theo IP.
        public int LoginPermitLimit { get; set; } = 10;
        public int LoginWindowMinutes { get; set; } = 5;

        // Upload/scan: trần số lần quét mỗi người mỗi ngày, phân vùng theo userId.
        public int UploadPermitLimit { get; set; } = 50;
        public int UploadWindowHours { get; set; } = 24;
    }
}
