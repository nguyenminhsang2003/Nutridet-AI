using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nutridet_ai_api.Application;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Infrastructure;

namespace nutridet_ai_api.Controllers
{
    [ApiController]
    [Route("api/invoke")]
    [Route("api/v1/invoke")]
    public class InvokeController : ApiControllerBase
    {
        private readonly IApplicationFacade _applicationFacade;
        public InvokeController(IApplicationFacade applicationFacade)
        {
            _applicationFacade = applicationFacade;
        }
        [Authorize]
        [HttpGet("get-invoke")]
        public async Task<IActionResult> GetInvoke([FromQuery] int scanImageId)
        {
            if (scanImageId <= 0)
            {
                return InvalidArgument("scanImageId is invalid.");
            }

            var userIdClaim = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                return UnauthorizedError("Authenticated user is invalid.");
            }

            var invoke = await _applicationFacade.GetHealthInvoiceAsync(scanImageId, userId);
            if (invoke == null)
            {
                return NotFoundError("Health invoice was not found.");
            }

            return Ok(invoke);
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllInvoke([FromQuery] FilterInvoke filterInvoke)
        {
            var userIdClaim = User.FindFirst("userId")?.Value;

            if (!int.TryParse(userIdClaim, out int userId) || userId <= 0)
            {
                return UnauthorizedError("Authenticated user is invalid.");
            }

            if (filterInvoke.startDate != null && filterInvoke.endDate != null && filterInvoke.startDate > filterInvoke.endDate)
            {
                return InvalidArgument("startDate must not be later than endDate.");
            }

            var history = await _applicationFacade.GetScanHistoryAsync(
                userId,
                filterInvoke.startDate,
                filterInvoke.endDate,
                filterInvoke.page,
                filterInvoke.pageSize);

            return Ok(history);
        }
    }
}
