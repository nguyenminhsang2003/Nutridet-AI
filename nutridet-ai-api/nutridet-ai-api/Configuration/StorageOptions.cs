namespace nutridet_ai_api.Configuration
{
    public sealed class StorageOptions
    {
        public const string SectionName = "Storage";

        public string ScanImageDirectory { get; set; } = "wwwroot/scan-images";
        public string PublicBasePath { get; set; } = "/scan-images";
        public int RetentionDays { get; set; } = 365;
    }
}
