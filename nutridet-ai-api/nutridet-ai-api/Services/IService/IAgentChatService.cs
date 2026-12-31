using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Services.IService
{
    public interface IAgentChatService
    {
        Task<AgentChatResponse> AskAsync(string message, CancellationToken cancellationToken = default);
    }
}
