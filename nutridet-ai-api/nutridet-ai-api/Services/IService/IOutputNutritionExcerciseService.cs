using nutridet_ai_api.DTO;
using nutridet_ai_api.Models;

namespace nutridet_ai_api.Services.IService
{
    public interface IOutputNutritionExcerciseService
    {
        Task<List<OutputNutritionExcerciseDto>> CreateExercisesAsync(int scanImageId, int outputNutritionId, int userId);
        Task<bool> SetIsDoneAsync(int id, int userId, bool isDone);
    }
}
