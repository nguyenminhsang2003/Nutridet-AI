using nutridet_ai_api.DTO;
using nutridet_ai_api.Models;
using nutridet_ai_api.Repositories.IRepositories;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Services
{
    public class OutputNutritionExcerciseService : IOutputNutritionExcerciseService
    {
        private readonly INutritionExcerciseRuleReponsitory _nutritionExcerciseRuleReponsitory;
        private readonly IOutputNutritionRepository _outputNutritionRepository;
        private readonly IOutputNutritionExcerciseReponsitory _outputNutritionExcerciseReponsitory;


        public OutputNutritionExcerciseService(
                                            INutritionExcerciseRuleReponsitory nutritionExcerciseRuleReponsitory,
                                            IOutputNutritionRepository outputNutritionRepository,
                                            IOutputNutritionExcerciseReponsitory outputNutritionExcerciseReponsitory)
        {
            _nutritionExcerciseRuleReponsitory = nutritionExcerciseRuleReponsitory;
            _outputNutritionRepository = outputNutritionRepository;
            _outputNutritionExcerciseReponsitory = outputNutritionExcerciseReponsitory;
        }

        public async Task<List<OutputNutritionExcerciseDto>> CreateExercisesAsync(int scanImageId, int outputNutritionId, int userId)
        {
            if (scanImageId <= 0 || outputNutritionId <= 0 || userId <= 0)
            {
                throw new ArgumentException("scanImageId, outputNutritionId and userId must be positive.");
            }

            var outputNutrition = await _outputNutritionRepository.GetOutputNutritionsByIdAsync(outputNutritionId, userId);
            if (outputNutrition == null || outputNutrition.ScanImageId != scanImageId)
            {
                throw new KeyNotFoundException("Output nutrition was not found for the current user.");
            }

            var listResults = new List<OutputNutritionExcerciseDto>();

            var listNutritionExcerciseRule = await _nutritionExcerciseRuleReponsitory.GetAllNutritionExcerciseRuleAsync();

            // Avoid creating duplicate exercise rows if this operation is retried.
            if (outputNutrition.OutputNutritionExcercises.Count > 0)
            {
                return outputNutrition.OutputNutritionExcercises.Select(item => new OutputNutritionExcerciseDto
                {
                    Id = item.Id,
                    Nutrient = item.Nutrient,
                    OriginalValue = item.OriginalValue,
                    Excercise = item.Excercise,
                    ExcerciseValue = item.ExcerciseValue,
                    Unit = item.Unit,
                    IsDone = item.IsDone
                }).ToList();
            }

            var outputNutritionDto = new OutputNutritionDto
            {
                energyKcal = outputNutrition.EnergyKcal,
                carbohydrateG = outputNutrition.CarbohydrateG,
                sugarG = outputNutrition.SugarG,
                proteinG = outputNutrition.ProteinG,
                fatG = outputNutrition.FatG,
                saturatedFatG = outputNutrition.SaturatedFatG,
                fiberG = outputNutrition.FiberG,
                sodiumMg = outputNutrition.SodiumMg,
                cholesterolMg = outputNutrition.CholesterolMg
            };
            outputNutritionDto.Validate();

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

            foreach (var item in result)
            {
                var nutritionVisualRule = listNutritionExcerciseRule.FirstOrDefault(a => a.Nutrient == item.Name);
                if (nutritionVisualRule == null) continue;

                var outputNutritionExcercise = new OutputNutritionExcercise();
                outputNutritionExcercise.OutputNutritionId = outputNutritionId;
                outputNutritionExcercise.Nutrient = item.Name;
                outputNutritionExcercise.OriginalValue = item.Value as decimal?;

                if (outputNutritionExcercise.OriginalValue == null || outputNutritionExcercise.OriginalValue <= 0) continue;

                if (nutritionVisualRule.ReferenceAmount <= 0)
                {
                    continue;
                }

                outputNutritionExcercise.Excercise = nutritionVisualRule.Excercise;
                outputNutritionExcercise.ExcerciseValue = outputNutritionExcercise.OriginalValue / nutritionVisualRule.ReferenceAmount;
                if(outputNutritionExcercise.ExcerciseValue == null || outputNutritionExcercise.ExcerciseValue <= 0) continue;

                outputNutritionExcercise.Unit = nutritionVisualRule.Unit;

                var itemResult = await _outputNutritionExcerciseReponsitory.SaveOutputNutritionExcerciseAsync(outputNutritionExcercise);
                listResults.Add(new OutputNutritionExcerciseDto()
                {
                    Id = itemResult.Id,
                    Nutrient = itemResult.Nutrient,
                    OriginalValue = itemResult.OriginalValue,
                    Excercise = itemResult.Excercise,
                    ExcerciseValue = itemResult.ExcerciseValue,
                    Unit = itemResult.Unit,
                    IsDone = itemResult.IsDone
                });
            }

            return listResults;
        }
        public async Task<bool> SetIsDoneAsync(int id, int userId, bool isDone)
        {
            return await _outputNutritionExcerciseReponsitory.SetIsDoneAsync(id, userId, isDone);
        }
    }
}
