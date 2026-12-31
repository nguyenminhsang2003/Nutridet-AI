using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nutridet_ai_api.Application;
using nutridet_ai_api.Infrastructure;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/ledger")]
    [Route("api/v1/ledger")]
    public class LedgerController : ApiControllerBase
    {
        private readonly IApplicationFacade _applicationFacade;
        private readonly IClock _clock;

        public LedgerController(IApplicationFacade applicationFacade, IClock clock)
        {
            _applicationFacade = applicationFacade;
            _clock = clock;
        }

        [HttpGet("daily")]
        public async Task<IActionResult> GetDaily([FromQuery] DateTime? date)
        {
            var userIdClaim = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                return UnauthorizedError("Authenticated user is invalid.");
            }

            var targetDate = date?.Date ?? _clock.Now.Date;
            var ledger = await _applicationFacade.GetDailyLedgerAsync(userId, targetDate);
            return Ok(ledger);
        }
    }
}
