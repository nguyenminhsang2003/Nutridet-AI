namespace nutridet_ai_api.DTO
{
    public class AiExtractionResultDto
    {
        public string Provider { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string PromptVersion { get; set; } = string.Empty;
        public decimal? Confidence { get; set; }
        public string ConfidenceStatus { get; set; } = "unknown";
        public List<string> Assumptions { get; set; } = new();
        public List<string> MissingFields { get; set; } = new();
        public OutputNutritionDto Nutrition { get; set; } = new();
        public string RawResponse { get; set; } = string.Empty;
    }
}
