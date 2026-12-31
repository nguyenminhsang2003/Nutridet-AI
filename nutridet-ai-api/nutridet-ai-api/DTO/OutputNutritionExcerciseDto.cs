namespace nutridet_ai_api.DTO
{
    public class OutputNutritionExcerciseDto
    {
        public int Id { get; set; }
        public string Nutrient { get; set; } = string.Empty;
        public decimal? OriginalValue { get; set; }
        public string Excercise { get; set; } = string.Empty;
        public decimal? ExcerciseValue { get; set; }
        public string Unit { get; set; } = string.Empty;
        public bool IsDone { get; set; }
    }
}
