using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Infrastructure;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Controllers
{
    [ApiController]
    [Route("api/v1/agent")]
    public class AgentController : ApiControllerBase
    {
        private readonly IAgentChatService _agentChatService;
        private readonly IAuditLogger _auditLogger;

        public AgentController(IAgentChatService agentChatService, IAuditLogger auditLogger)
        {
            _agentChatService = agentChatService;
            _auditLogger = auditLogger;
        }

        [Authorize]
        [EnableRateLimiting("upload")]
        [HttpPost("chat")]
        public async Task<IActionResult> Chat(
            [FromBody] AgentChatRequest request,
            CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                return UnauthorizedError("Authenticated user is invalid.");
            }

            var result = await _agentChatService.AskAsync(request.Message, cancellationToken);
            _auditLogger.Record("agent_chat", userId, "ok", new { tools = result.ToolsUsed });
            return Ok(result);
        }
    }
}
