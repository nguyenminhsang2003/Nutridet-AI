using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using nutridet_ai_api.Application;
using nutridet_ai_api.Configuration;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Infrastructure;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Agent
{
    // Agent MVP chỉ đọc: vòng gọi tool với Gemini function-calling.
    // Mọi dữ liệu đi qua IAgentToolBoundary (ownership lấy từ JWT, không nhận userId).
    public sealed class AgentChatService : IAgentChatService
    {
        private const int MaxToolIterations = 5;

        // Gemini nhận function response trong content có role này. Nếu provider đổi
        // định dạng, chỉ cần sửa một chỗ (xem tools/agent-eval/README.md).
        private const string ToolResponseRole = "function";

        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly HttpClient _httpClient;
        private readonly ProviderOptions _options;
        private readonly IAgentToolBoundary _tools;
        private readonly IClock _clock;
        private readonly ILogger<AgentChatService> _logger;

        public AgentChatService(
            IHttpClientFactory httpClientFactory,
            IOptions<ProviderOptions> providerOptions,
            IAgentToolBoundary tools,
            IClock clock,
            ILogger<AgentChatService> logger)
        {
            _httpClient = httpClientFactory.CreateClient("Gemini");
            _options = providerOptions.Value;
            _tools = tools;
            _clock = clock;
            _logger = logger;
        }

        public async Task<AgentChatResponse> AskAsync(string message, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                throw new ArgumentException("Message is required.", nameof(message));
            }

            if (string.IsNullOrWhiteSpace(_options.ApiKey))
            {
                throw new ProviderException("provider_not_configured", "Gemini provider is not configured.");
            }

            var toolsUsed = new List<string>();

            // Lịch sử hội thoại gửi cho model: bắt đầu bằng câu hỏi của người dùng.
            var contents = new List<object>
            {
                new { role = "user", parts = new object[] { new { text = message } } }
            };

            for (var iteration = 0; iteration < MaxToolIterations; iteration++)
            {
                using var responseDoc = await CallGeminiAsync(contents, cancellationToken);
                var candidateContent = GetCandidateContent(responseDoc.RootElement);

                var functionCalls = ExtractFunctionCalls(candidateContent);
                if (functionCalls.Count == 0)
                {
                    return new AgentChatResponse
                    {
                        Reply = ExtractText(candidateContent),
                        ToolsUsed = toolsUsed
                    };
                }

                // Gửi lại đúng content functionCall của model, rồi đính kèm kết quả tool.
                contents.Add(JsonElementToObject(candidateContent));
                foreach (var call in functionCalls)
                {
                    toolsUsed.Add(call.Name);
                    var result = await InvokeToolAsync(call.Name, call.Args, cancellationToken);
                    contents.Add(new
                    {
                        role = ToolResponseRole,
                        parts = new object[]
                        {
                            new
                            {
                                functionResponse = new
                                {
                                    name = call.Name,
                                    response = result
                                }
                            }
                        }
                    });
                }
            }

            // Hết số vòng mà model vẫn đòi gọi tool.
            return new AgentChatResponse
            {
                Reply = "Xin lỗi, mình chưa tổng hợp được câu trả lời. Bạn thử hỏi cụ thể hơn nhé.",
                ToolsUsed = toolsUsed
            };
        }

        private async Task<JsonDocument> CallGeminiAsync(
            List<object> contents,
            CancellationToken cancellationToken)
        {
            var url = $"{_options.BaseUrl.TrimEnd('/')}/models/{_options.Model}:generateContent?key={_options.ApiKey}";
            var body = new
            {
                systemInstruction = new { parts = new object[] { new { text = AgentSystemPrompt.Text } } },
                contents,
                tools = AgentToolDefinitions.BuildTools()
            };

            using var content = new StringContent(
                JsonSerializer.Serialize(body, JsonOptions),
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.PostAsync(url, content, cancellationToken);
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                throw new ProviderException("provider_unavailable", "Gemini provider timed out.", ex) { IsTimeout = true };
            }
            catch (HttpRequestException ex)
            {
                throw new ProviderException("provider_unavailable", "Gemini provider is unavailable.", ex);
            }

            using (response)
            {
                var responseString = await response.Content.ReadAsStringAsync(cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Agent provider request failed: {Status}", response.StatusCode);
                    throw new ProviderException("provider_request_failed", "Gemini provider rejected the request.");
                }

                try
                {
                    return JsonDocument.Parse(responseString);
                }
                catch (JsonException ex)
                {
                    throw new ProviderException("provider_invalid_response", "Gemini provider returned invalid JSON.", ex);
                }
            }
        }

        private async Task<object> InvokeToolAsync(string name, JsonElement args, CancellationToken cancellationToken)
        {
            try
            {
                switch (name)
                {
                    case AgentToolDefinitions.GetDailyLedger:
                    {
                        var date = ReadDate(args, "date") ?? _clock.Now.Date;
                        return await _tools.GetDailyLedgerAsync(date);
                    }
                    case AgentToolDefinitions.GetScanHistory:
                    {
                        var input = new AgentScanHistoryInput
                        {
                            StartDate = ReadDate(args, "startDate"),
                            EndDate = ReadDate(args, "endDate"),
                            Page = ReadInt(args, "page") ?? 1,
                            PageSize = ReadInt(args, "pageSize") ?? 10
                        };
                        return await _tools.GetScanHistoryAsync(input);
                    }
                    case AgentToolDefinitions.GetDebtEngineRule:
                        return _tools.GetDebtEngineRule();
                    default:
                        return new { error = $"Unknown tool: {name}" };
                }
            }
            catch (ArgumentException ex)
            {
                return new { error = ex.Message };
            }
            catch (Exception ex)
            {
                // Không lộ chi tiết nội bộ cho model; chỉ báo thất bại.
                _logger.LogError(ex, "Agent tool {Tool} failed", name);
                return new { error = "Tool execution failed." };
            }
        }

        private readonly record struct FunctionCall(string Name, JsonElement Args);

        private static List<FunctionCall> ExtractFunctionCalls(JsonElement content)
        {
            var calls = new List<FunctionCall>();
            if (!content.TryGetProperty("parts", out var parts) || parts.ValueKind != JsonValueKind.Array)
            {
                return calls;
            }

            foreach (var part in parts.EnumerateArray())
            {
                if (part.TryGetProperty("functionCall", out var fc) &&
                    fc.TryGetProperty("name", out var nameEl) &&
                    nameEl.ValueKind == JsonValueKind.String)
                {
                    var args = fc.TryGetProperty("args", out var a) ? a.Clone() : default;
                    calls.Add(new FunctionCall(nameEl.GetString()!, args));
                }
            }

            return calls;
        }

        private static JsonElement GetCandidateContent(JsonElement root)
        {
            if (!root.TryGetProperty("candidates", out var candidates) ||
                candidates.ValueKind != JsonValueKind.Array || candidates.GetArrayLength() == 0 ||
                !candidates[0].TryGetProperty("content", out var content))
            {
                throw new ProviderException("provider_invalid_response", "Gemini provider returned no candidate.");
            }

            return content.Clone();
        }

        private static string ExtractText(JsonElement content)
        {
            if (content.TryGetProperty("parts", out var parts) && parts.ValueKind == JsonValueKind.Array)
            {
                var sb = new StringBuilder();
                foreach (var part in parts.EnumerateArray())
                {
                    if (part.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String)
                    {
                        sb.Append(text.GetString());
                    }
                }

                if (sb.Length > 0)
                {
                    return sb.ToString().Trim();
                }
            }

            throw new ProviderException("provider_invalid_response", "Gemini provider returned no text.");
        }

        private static object JsonElementToObject(JsonElement element)
        {
            // Giữ nguyên content functionCall của model để gửi lại cho provider.
            return JsonSerializer.Deserialize<object>(element.GetRawText())!;
        }

        private static DateTime? ReadDate(JsonElement args, string name)
        {
            if (args.ValueKind == JsonValueKind.Object &&
                args.TryGetProperty(name, out var value) &&
                value.ValueKind == JsonValueKind.String &&
                DateTime.TryParse(value.GetString(), out var parsed))
            {
                return parsed.Date;
            }

            return null;
        }

        private static int? ReadInt(JsonElement args, string name)
        {
            if (args.ValueKind == JsonValueKind.Object && args.TryGetProperty(name, out var value))
            {
                if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var n))
                {
                    return n;
                }

                if (value.ValueKind == JsonValueKind.String && int.TryParse(value.GetString(), out var parsed))
                {
                    return parsed;
                }
            }

            return null;
        }
    }
}
