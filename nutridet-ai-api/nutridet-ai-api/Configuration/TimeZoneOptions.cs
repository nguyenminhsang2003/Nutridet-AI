namespace nutridet_ai_api.Configuration
{
    public sealed class TimeZoneOptions
    {
        public const string SectionName = "TimeZone";

        // MVP is Vietnam-only. Database timestamps remain timestamp without time zone
        // and are written/read as local wall-clock time in this zone.
        public string Id { get; set; } = "Asia/Ho_Chi_Minh";
    }
}
