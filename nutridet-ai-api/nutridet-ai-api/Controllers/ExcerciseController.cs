using Microsoft.AspNetCore.Mvc;
using nutridet_ai_api.Infrastructure;

namespace nutridet_ai_api.Controllers
{
    [ApiController]
    [Route("api/excercise")]
    public class ExcerciseController : ApiControllerBase
    {
        [HttpGet]
        public IActionResult Deprecated()
        {
            return Error(
                StatusCodes.Status410Gone,
                "legacy_route_deprecated",
                "Use /api/v1/exercise instead.");
        }
    }
}
