namespace nutridet_ai_api.Models
{
    public static class ScanStatuses
    {
        public const string Processing = "processing";
        public const string Extracted = "extracted";
        public const string Completed = "completed";
        public const string NeedsConfirmation = "needs_confirmation";
        public const string Failed = "failed";
        public const string Rejected = "rejected";
    }
}
