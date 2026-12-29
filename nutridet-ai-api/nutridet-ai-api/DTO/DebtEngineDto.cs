namespace nutridet_ai_api.DTO
{
    public class DebtEngineResultDto
    {
        public string RuleVersion { get; set; } = "mvp-v1";
        public decimal SugarCubes { get; set; }
        public decimal WorkoutMinutes { get; set; }
        public decimal HealthDamageScore { get; set; }
        public string FeedbackLevel { get; set; } = "low";
    }
}
