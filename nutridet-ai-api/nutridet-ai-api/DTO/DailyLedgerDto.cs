namespace nutridet_ai_api.DTO
{
    public class DailyLedgerItemDto
    {
        public int ScanImageId { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public string DebtRuleVersion { get; set; } = string.Empty;
        public OutputNutritionDto Nutrition { get; set; } = new();
        public decimal SugarCubes { get; set; }
        public decimal WorkoutMinutes { get; set; }
        public decimal HealthDamageScore { get; set; }
    }

    public class DailyLedgerDto
    {
        public DateTimeOffset Date { get; set; }
        public string DebtRuleVersion { get; set; } = string.Empty;
        public int ScanCount { get; set; }
        public decimal TotalCalories { get; set; }
        public decimal TotalSugarGrams { get; set; }
        public decimal TotalSugarCubes { get; set; }
        public decimal TotalWorkoutMinutes { get; set; }
        public decimal TotalHealthDamageScore { get; set; }
        public List<DailyLedgerItemDto> Items { get; set; } = new();
    }
}
