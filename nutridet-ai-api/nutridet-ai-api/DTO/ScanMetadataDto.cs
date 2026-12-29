namespace nutridet_ai_api.DTO
{
    public class ScanMetadataDto
    {
        public string Status { get; set; } = string.Empty;
        public string? AiProvider { get; set; }
        public string? AiModel { get; set; }
        public string? PromptVersion { get; set; }
        public decimal? AiConfidence { get; set; }
        public string? ConfidenceStatus { get; set; }
        public string? AssumptionsJson { get; set; }
        public string? MissingFieldsJson { get; set; }
        public string? FailureReason { get; set; }
    }
}
