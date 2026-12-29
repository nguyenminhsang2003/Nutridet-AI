namespace nutridet_ai_api.DTO
{
    public class HealthInvoiceDto
    {
        public int ScanImageId { get; set; }
        public int? OutputNutritionId { get; set; }
        public string Status { get; set; } = "completed";
        public ScanProcessingStatusDto Processing { get; set; } = new();
        public OutputNutritionDto Nutrition { get; set; } = new();
        public List<OutputNutritionVisualDto> Visuals { get; set; } = new();
        public List<OutputNutritionExcerciseDto> Exercises { get; set; } = new();
        public DebtEngineResultDto? Debt { get; set; }
    }
}
