using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nutridet_ai_api.Repositories.IRepositories;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Controllers
{
    [ApiController]
    [Route("api/excercise")]
    public class ExcerciseController : ControllerBase
    {
        private readonly IOutputNutritionExcerciseService _outputNutritionExcerciseService;
        private readonly IOutputNutritionRepository _outputNutritionRepository;

        public ExcerciseController(
            IOutputNutritionExcerciseService outputNutritionExcerciseService,
            IOutputNutritionRepository outputNutritionRepository)
        {
            _outputNutritionExcerciseService = outputNutritionExcerciseService;
            _outputNutritionRepository = outputNutritionRepository;
        }
        [Authorize]
        [HttpPost("create-excercise")]
        public async Task<IActionResult> CreateExcercise([FromQuery] int scanImageId, [FromQuery] int outputNutritionId)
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

            var outputNutrition = await _outputNutritionRepository.GetOutputNutritionsByIdAsync(outputNutritionId, userId);
            if (outputNutrition == null || outputNutrition.ScanImageId != scanImageId)
            {
                return NotFound(new { message = "output nutrition is not found" });
            }

            var listExcercise = await _outputNutritionExcerciseService.CreateExercisesAsync(
                scanImageId,
                outputNutritionId,
                userId);

            return Ok(listExcercise);
        }

        [Authorize]
        [HttpPatch("update-isDone")]
        public async Task<IActionResult> ChangeIsDone([FromQuery] int outputNutritionExcerciseId)
        {
            if (outputNutritionExcerciseId <= 0)
            {
                return BadRequest(new { message = "outputNutritionExcerciseId is invalid" });
            }

            var userIdClaim = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                return Unauthorized(new { message = "userId is invalid" });
            }

            if (!await _outputNutritionExcerciseService.ChangeIsDoneAsync(outputNutritionExcerciseId, userId))
            {
                return NotFound(new { message = "exercise is not found" });
            }

            return Ok(new { message = "Update successful" });
        }
    }
}
