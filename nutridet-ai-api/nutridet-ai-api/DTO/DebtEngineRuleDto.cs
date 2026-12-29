namespace nutridet_ai_api.DTO
{
    public class DebtEngineRuleDto
    {
        public string RuleVersion { get; set; } = string.Empty;
        public decimal SugarGramsPerCube { get; set; }
        public decimal SugarGramsPerWorkoutMinute { get; set; }
        public decimal SugarCubeScoreWeight { get; set; }
        public decimal CaloriesScoreDivisor { get; set; }
        public decimal MaxHealthDamageScore { get; set; }
        public decimal MediumScoreThreshold { get; set; }
        public decimal HighScoreThreshold { get; set; }
    }
}
