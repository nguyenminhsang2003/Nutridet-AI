using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nutridet_ai_api.Application;
using nutridet_ai_api.Infrastructure;

namespace nutridet_ai_api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/debt-engine")]
    [Route("api/v1/debt-engine")]
    public class DebtEngineController : ApiControllerBase
    {
        private readonly IApplicationFacade _applicationFacade;

        public DebtEngineController(IApplicationFacade applicationFacade)
        {
            _applicationFacade = applicationFacade;
        }

        [HttpGet("rule")]
        public IActionResult GetCurrentRule()
        {
            return Ok(_applicationFacade.GetDebtEngineRule());
        }
    }
}
