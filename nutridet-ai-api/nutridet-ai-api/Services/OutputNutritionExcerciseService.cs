using nutridet_ai_api.DTO;
using nutridet_ai_api.Models;
using nutridet_ai_api.Repositories.IRepositories;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Services
{
    public class OutputNutritionExcerciseService : IOutputNutritionExcerciseService
    {
        private readonly NutridetAiDbContext _context;
        private readonly INutritionExcerciseRuleReponsitory _nutritionExcerciseRuleReponsitory;
        private readonly IOutputNutritionRepository _outputNutritionRepository;
        private readonly IOutputNutritionExcerciseReponsitory _outputNutritionExcerciseReponsitory;
        private readonly IScanImageRepository _scanImageRepository;


        public OutputNutritionExcerciseService(NutridetAiDbContext context, 
                                            INutritionExcerciseRuleReponsitory nutritionExcerciseRuleReponsitory,
                                            IOutputNutritionRepository outputNutritionRepository,
                                            IOutputNutritionExcerciseReponsitory outputNutritionExcerciseReponsitory,
                                            IScanImageRepository scanImageRepository)
        {
            _context = context;
            _nutritionExcerciseRuleReponsitory = nutritionExcerciseRuleReponsitory;
            _outputNutritionRepository = outputNutritionRepository;
            _outputNutritionExcerciseReponsitory = outputNutritionExcerciseReponsitory;
            _scanImageRepository = scanImageRepository;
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

            // The scan remains visible after exercise calculation. Soft-delete is a separate concern.
            var scanImage = await _scanImageRepository.GetInvokeAsync(scanImageId, userId);
            if (scanImage == null)
            {
                throw new KeyNotFoundException("Scan image was not found for the current user.");
            }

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

            var outputNutritionDto = new OutputNutritionDto()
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
            var result = typeof(OutputNutritionDto).GetProperties()
                        .Select(p => new
                        {
                            Name = p.Name,
                            Value = p.GetValue(outputNutritionDto)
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
        public async Task<bool> ChangeIsDoneAsync(int id, int userId)
        {
            return await _outputNutritionExcerciseReponsitory.ChangeIsDoneAsync(id, userId);
        }
    }
}
