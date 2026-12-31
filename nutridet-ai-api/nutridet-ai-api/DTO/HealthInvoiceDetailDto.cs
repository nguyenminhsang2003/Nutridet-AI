namespace nutridet_ai_api.DTO
{
    public class HealthInvoiceDetailDto
    {
        public int ScanImageId { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public string? ImageUrl { get; set; }
        public string Status { get; set; } = string.Empty;
        public ScanProcessingStatusDto Processing { get; set; } = new();
        public string? AiProvider { get; set; }
        public string? AiModel { get; set; }
        public string? PromptVersion { get; set; }
        public decimal? AiConfidence { get; set; }
        public string? ConfidenceStatus { get; set; }
        public string? AssumptionsJson { get; set; }
        public string? MissingFieldsJson { get; set; }
        public string? FailureReason { get; set; }
        public OutputNutritionDto? Nutrition { get; set; }
        public List<OutputNutritionVisualDto> Visuals { get; set; } = new();
        public List<OutputNutritionExcerciseDto> Exercises { get; set; } = new();
        public DebtEngineResultDto? Debt { get; set; }
    }
}
