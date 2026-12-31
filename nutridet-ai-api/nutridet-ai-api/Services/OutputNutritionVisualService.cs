using nutridet_ai_api.DTO;
using nutridet_ai_api.Models;
using nutridet_ai_api.Repositories.IRepositories;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Services
{
    public class OutputNutritionVisualService : IOutputNutritionVisualService
    {
        private readonly INutritionVisualRuleReponsitory _nutritionVisualRuleReponsitory;
        private readonly IOutputNutritionVisualReponsitory _outputNutritionVisualReponsitory;
        public OutputNutritionVisualService(
                                            INutritionVisualRuleReponsitory nutritionVisualRuleReponsitory,
                                            IOutputNutritionVisualReponsitory outputNutritionVisualReponsitory)
        {
            _nutritionVisualRuleReponsitory = nutritionVisualRuleReponsitory;
            _outputNutritionVisualReponsitory = outputNutritionVisualReponsitory;
        }
        public async Task<List<OutputNutritionVisualDto>> ConvertNutritionAsync(int outputNutritionId, OutputNutritionDto outputNutritionDto)
        {
            if (outputNutritionId <= 0)
            {
                throw new ArgumentException("outputNutritionId must be positive.", nameof(outputNutritionId));
            }

            ArgumentNullException.ThrowIfNull(outputNutritionDto);
            outputNutritionDto.Validate();
            var listResults = new List<OutputNutritionVisualDto>();

            var listNutritionVisualRule = await _nutritionVisualRuleReponsitory.GetAllNutritionVisualRuleAsync();

            var nutritionProperties = new Dictionary<string, decimal?>
            {
                [nameof(OutputNutritionDto.energyKcal)] = outputNutritionDto.energyKcal,
                [nameof(OutputNutritionDto.carbohydrateG)] = outputNutritionDto.carbohydrateG,
                [nameof(OutputNutritionDto.sugarG)] = outputNutritionDto.sugarG,
                [nameof(OutputNutritionDto.proteinG)] = outputNutritionDto.proteinG,
                [nameof(OutputNutritionDto.fatG)] = outputNutritionDto.fatG,
                [nameof(OutputNutritionDto.saturatedFatG)] = outputNutritionDto.saturatedFatG,
                [nameof(OutputNutritionDto.fiberG)] = outputNutritionDto.fiberG,
                [nameof(OutputNutritionDto.sodiumMg)] = outputNutritionDto.sodiumMg,
                [nameof(OutputNutritionDto.cholesterolMg)] = outputNutritionDto.cholesterolMg
            };
            var result = nutritionProperties.Select(item => new
            {
                Name = item.Key,
                Value = item.Value
            }).ToList();
            foreach( var item in result )
            {
                var nutritionVisualRule = listNutritionVisualRule.FirstOrDefault(a => a.Nutrient == item.Name);
                if( nutritionVisualRule == null ) continue;

                var outputNutritionVisual = new OutputNutritionVisual();
                outputNutritionVisual.OutputNutritionId = outputNutritionId;
                outputNutritionVisual.Nutrient = item.Name;
                outputNutritionVisual.OriginalValue = item.Value as decimal?;
                if (outputNutritionVisual.OriginalValue == null || outputNutritionVisual.OriginalValue <= 0) continue;

                if (nutritionVisualRule.ReferenceAmount <= 0)
                {
                    continue;
                }

                outputNutritionVisual.VisualName = nutritionVisualRule.VisualName;
                outputNutritionVisual.VisualValue = outputNutritionVisual.OriginalValue / nutritionVisualRule.ReferenceAmount;
                if (outputNutritionVisual.VisualValue == null || outputNutritionVisual.VisualValue <= 0) continue;

                var itemResult = await _outputNutritionVisualReponsitory.SaveOutputNutritionVisualAsync(outputNutritionVisual);
                listResults.Add(new OutputNutritionVisualDto()
                {
                    Nutrient = itemResult.Nutrient,
                    OriginalValue = itemResult.OriginalValue,
                    VisualName = itemResult.VisualName,
                    VisualAmount = itemResult.VisualValue,
                });
            }

            return listResults;
        }
    }
}
