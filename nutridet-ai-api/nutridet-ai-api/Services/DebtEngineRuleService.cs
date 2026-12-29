using Microsoft.Extensions.Options;
using nutridet_ai_api.Configuration;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Services
{
    public class DebtEngineRuleService : IDebtEngineRuleService
    {
        private readonly DebtEngineOptions _options;

        public DebtEngineRuleService(IOptions<DebtEngineOptions> options)
        {
            _options = options.Value;
        }

        public DebtEngineRuleDto GetCurrentRule()
        {
            return new DebtEngineRuleDto
            {
                RuleVersion = _options.RuleVersion,
                SugarGramsPerCube = _options.SugarGramsPerCube,
                SugarGramsPerWorkoutMinute = _options.SugarGramsPerWorkoutMinute,
                SugarCubeScoreWeight = _options.SugarCubeScoreWeight,
                CaloriesScoreDivisor = _options.CaloriesScoreDivisor,
                MaxHealthDamageScore = _options.MaxHealthDamageScore,
                MediumScoreThreshold = _options.MediumScoreThreshold,
                HighScoreThreshold = _options.HighScoreThreshold
            };
        }
    }
}
