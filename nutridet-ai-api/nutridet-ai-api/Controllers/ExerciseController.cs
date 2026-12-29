using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nutridet_ai_api.Repositories.IRepositories;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/exercise")]
    [Route("api/v1/exercise")]
    public class ExerciseController : ControllerBase
    {
        private readonly IOutputNutritionExcerciseService _exerciseService;
        private readonly IOutputNutritionRepository _nutritionRepository;

        public ExerciseController(
            IOutputNutritionExcerciseService exerciseService,
            IOutputNutritionRepository nutritionRepository)
        {
            _exerciseService = exerciseService;
            _nutritionRepository = nutritionRepository;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromQuery] int scanImageId, [FromQuery] int outputNutritionId)
        {
            if (scanImageId <= 0 || outputNutritionId <= 0)
            {
                return BadRequest(new { message = "outputNutritionId and scanImageId are invalid" });
            }

            var userIdClaim = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                return Unauthorized(new { message = "userId is invalid" });
            }

            var nutrition = await _nutritionRepository.GetOutputNutritionsByIdAsync(outputNutritionId, userId);
            if (nutrition == null || nutrition.ScanImageId != scanImageId)
            {
                return NotFound(new { message = "output nutrition is not found" });
            }

            return Ok(await _exerciseService.CreateExercisesAsync(scanImageId, outputNutritionId, userId));
        }

        [HttpPatch("{exerciseId:int}/completion")]
        public async Task<IActionResult> UpdateCompletion(int exerciseId)
        {
            if (exerciseId <= 0)
            {
                return BadRequest(new { message = "exerciseId is invalid" });
            }

            var userIdClaim = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                return Unauthorized(new { message = "userId is invalid" });
            }

            if (!await _exerciseService.ChangeIsDoneAsync(exerciseId, userId))
            {
                return NotFound(new { message = "exercise is not found" });
            }

            return Ok(new { message = "Exercise completion updated" });
        }
    }
}
