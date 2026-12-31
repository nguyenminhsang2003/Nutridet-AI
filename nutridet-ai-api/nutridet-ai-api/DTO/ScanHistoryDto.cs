namespace nutridet_ai_api.DTO
{
    public class ScanHistoryItemDto
    {
        public int ScanImageId { get; set; }
        public string? ImageUrl { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? AiProvider { get; set; }
        public string? AiModel { get; set; }
        public string? PromptVersion { get; set; }
        public decimal? AiConfidence { get; set; }
        public string? ConfidenceStatus { get; set; }
        public string? FailureReason { get; set; }
        public int? OutputNutritionId { get; set; }
        public OutputNutritionDto? Nutrition { get; set; }
        public List<OutputNutritionVisualDto> Visuals { get; set; } = new();
        public List<OutputNutritionExcerciseDto> Exercises { get; set; } = new();
    }

    public class PagedScanHistoryDto
    {
        public List<ScanHistoryItemDto> Items { get; set; } = new();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
    }
}
