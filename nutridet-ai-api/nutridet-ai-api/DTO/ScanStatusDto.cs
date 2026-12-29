namespace nutridet_ai_api.DTO
{
    public class ScanProcessingStatusDto
    {
        public string Status { get; set; } = string.Empty;
        public string? FailureReason { get; set; }
        public string? AiProvider { get; set; }
        public string? AiModel { get; set; }
        public string? PromptVersion { get; set; }
        public decimal? AiConfidence { get; set; }
        public string? ConfidenceStatus { get; set; }
        public List<string> MissingFields { get; set; } = new();
        public List<string> Assumptions { get; set; } = new();
    }
}
