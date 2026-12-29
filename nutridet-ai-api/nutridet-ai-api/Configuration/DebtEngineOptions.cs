namespace nutridet_ai_api.Configuration
{
    public sealed class DebtEngineOptions
    {
        public const string SectionName = "DebtEngine";

        public string RuleVersion { get; set; } = "mvp-v1";
        public decimal SugarGramsPerCube { get; set; } = 4m;
        public decimal SugarGramsPerWorkoutMinute { get; set; } = 25m;
        public decimal SugarCubeScoreWeight { get; set; } = 5m;
        public decimal CaloriesScoreDivisor { get; set; } = 100m;
        public decimal MaxHealthDamageScore { get; set; } = 100m;
        public decimal MediumScoreThreshold { get; set; } = 25m;
        public decimal HighScoreThreshold { get; set; } = 60m;
    }
}
