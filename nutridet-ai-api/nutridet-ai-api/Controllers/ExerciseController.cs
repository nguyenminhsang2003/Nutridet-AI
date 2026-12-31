using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Infrastructure;
using nutridet_ai_api.Repositories.IRepositories;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/exercise")]
    [Route("api/v1/exercise")]
    public class ExerciseController : ApiControllerBase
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
                return InvalidArgument("outputNutritionId and scanImageId are invalid.");
            }

            var userIdClaim = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                return UnauthorizedError("Authenticated user is invalid.");
            }

            var nutrition = await _nutritionRepository.GetOutputNutritionsByIdAsync(outputNutritionId, userId);
            if (nutrition == null || nutrition.ScanImageId != scanImageId)
            {
                return NotFoundError("Output nutrition was not found.");
            }

            return Ok(await _exerciseService.CreateExercisesAsync(scanImageId, outputNutritionId, userId));
        }

        [HttpPatch("{exerciseId:int}/completion")]
        public async Task<IActionResult> UpdateCompletion(
            int exerciseId,
            [FromBody] ExerciseCompletionRequest request)
        {
            if (exerciseId <= 0)
            {
                return InvalidArgument("exerciseId is invalid.");
            }

            if (request.IsDone is null)
            {
                return InvalidArgument("isDone is required.");
            }

            var userIdClaim = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                return UnauthorizedError("Authenticated user is invalid.");
            }

            if (!await _exerciseService.SetIsDoneAsync(exerciseId, userId, request.IsDone.Value))
            {
                return NotFoundError("Exercise was not found.");
            }

            return Ok(new
            {
                code = "exercise_completion_updated",
                message = "Exercise completion updated.",
                traceId = HttpContext.TraceIdentifier
            });
        }
    }
}
