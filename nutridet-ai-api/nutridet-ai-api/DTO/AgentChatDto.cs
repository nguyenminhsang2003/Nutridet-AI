using System.ComponentModel.DataAnnotations;

namespace nutridet_ai_api.DTO
{
    public class AgentChatRequest
    {
        [Required]
        [MaxLength(2000)]
        public string Message { get; set; } = string.Empty;
    }

    public class AgentChatResponse
    {
        public string Reply { get; set; } = string.Empty;
        public List<string> ToolsUsed { get; set; } = new();
    }
}
