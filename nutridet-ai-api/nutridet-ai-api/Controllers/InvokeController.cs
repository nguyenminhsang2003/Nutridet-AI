using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nutridet_ai_api.Application;
using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Controllers
{
    [ApiController]
    [Route("api/invoke")]
    [Route("api/v1/invoke")]
    public class InvokeController : ControllerBase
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
                return BadRequest(new { message = "scanImageId is invalid" });
            }

            var userIdClaim = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                return Unauthorized(new { message = "userId is invalid" });
            }

            var invoke = await _applicationFacade.GetHealthInvoiceAsync(scanImageId, userId);
            if (invoke == null)
            {
                return NotFound(new { message = "invoke is not found" });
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
                return Unauthorized(new { message = "userId is invalid" });
            }

            if (filterInvoke.startDate != null && filterInvoke.endDate != null && filterInvoke.startDate > filterInvoke.endDate)
            {
                return BadRequest(new { message = "startDate is bigger than endDate" });
            }

            var history = await _applicationFacade.GetScanHistoryAsync(
                userId,
                filterInvoke.startDate,
                filterInvoke.endDate,
                filterInvoke.page,
                filterInvoke.pageSize);

            // Keep legacy fields temporarily for the current Angular client.
            return Ok(new
            {
                items = history.Items,
                page = history.Page,
                pageSize = history.PageSize,
                totalItems = history.TotalItems,
                totalPages = history.TotalPages,
                listInvoke = history.Items,
                total = history.TotalItems
            });
        }
    }
}
