using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nutridet_ai_api.Application;

namespace nutridet_ai_api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/ledger")]
    [Route("api/v1/ledger")]
    public class LedgerController : ControllerBase
    {
        private readonly IApplicationFacade _applicationFacade;

        public LedgerController(IApplicationFacade applicationFacade)
        {
            _applicationFacade = applicationFacade;
        }

        [HttpGet("daily")]
        public async Task<IActionResult> GetDaily([FromQuery] DateTime? date)
        {
            var userIdClaim = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                return Unauthorized(new { message = "userId is invalid" });
            }

            var targetDate = date?.Date ?? DateTime.Now.Date;
            var ledger = await _applicationFacade.GetDailyLedgerAsync(userId, targetDate);
            return Ok(ledger);
        }
    }
}
