using Microsoft.Extensions.Options;
using nutridet_ai_api.Configuration;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Infrastructure;
using nutridet_ai_api.Services.IService;
using System.Text;
using System.Text.Json;

namespace nutridet_ai_api.Services
{
    public class GeminiService : IGeminiService
    {
        private const string PromptVersion = "nutrition-v2";
        private readonly HttpClient _httpClient;
        private readonly ProviderOptions _options;

        public GeminiService(IHttpClientFactory httpClientFactory, IOptions<ProviderOptions> providerOptions)
        {
            _httpClient = httpClientFactory.CreateClient("Gemini");
            _options = providerOptions.Value;
        }

        public async Task<AiExtractionResultDto> GenerateAsync(
            string imageDataUrl,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_options.ApiKey))
            {
                throw new ProviderException("provider_not_configured", "Gemini provider is not configured.");
            }

            var url = $"{_options.BaseUrl.TrimEnd('/')}/models/{_options.Model}:generateContent?key={_options.ApiKey}";
            var (mimeType, base64Data) = ParseImageDataUrl(imageDataUrl);
            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new object[]
                        {
                            new { inline_data = new { mime_type = mimeType, data = base64Data } },
                            new { text = NutritionPrompt }
                        }
                    }
                }
            };

            using var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.PostAsync(url, content, cancellationToken);
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                throw new ProviderException("provider_unavailable", "Gemini provider timed out.", ex)
                {
                    IsTimeout = true
                };
            }
            catch (HttpRequestException ex)
            {
                throw new ProviderException("provider_unavailable", "Gemini provider is unavailable.", ex);
            }

            using (response)
            {
                if (!response.IsSuccessStatusCode)
                {
                    throw new ProviderException(
                        "provider_request_failed",
                        "Gemini provider rejected the request.");
                }

                var responseString = await response.Content.ReadAsStringAsync(cancellationToken);
                string text;
                try
                {
                    using var geminiJson = JsonDocument.Parse(responseString);
                    text = RemoveMarkdownFence(ExtractText(geminiJson.RootElement));
                }
                catch (JsonException ex)
                {
                    throw new ProviderException(
                        "provider_invalid_response",
                        "Gemini provider returned invalid JSON.",
                        ex);
                }

                OutputNutritionDto parsedNutrition;
                try
                {
                    parsedNutrition = JsonSerializer.Deserialize<OutputNutritionDto>(text)
                        ?? throw new JsonException("The provider response was empty.");
                    parsedNutrition.NormalizeBasis();
                    parsedNutrition.Validate();
                }
                catch (Exception ex) when (ex is JsonException or ArgumentException)
                {
                    throw new ProviderException(
                        "provider_invalid_response",
                        "Gemini provider returned invalid nutrition data.",
                        ex);
                }

                return BuildExtractionResult(parsedNutrition, text);
            }
        }

        private AiExtractionResultDto BuildExtractionResult(OutputNutritionDto nutrition, string rawText)
        {
            var values = new Dictionary<string, decimal?>
            {
                ["energyKcal"] = nutrition.energyKcal,
                ["carbohydrateG"] = nutrition.carbohydrateG,
                ["sugarG"] = nutrition.sugarG,
                ["proteinG"] = nutrition.proteinG,
                ["fatG"] = nutrition.fatG,
                ["saturatedFatG"] = nutrition.saturatedFatG,
                ["fiberG"] = nutrition.fiberG,
                ["sodiumMg"] = nutrition.sodiumMg,
                ["cholesterolMg"] = nutrition.cholesterolMg
            };
            var missingFields = values
                .Where(item => item.Value == null)
                .Select(item => item.Key)
                .ToList();
            var assumptions = missingFields.Count == 0
                ? new List<string>()
                : new List<string> { "Các trường không nhìn thấy trên ảnh được giữ null." };

            return new AiExtractionResultDto
            {
                Provider = "Gemini",
                Model = _options.Model,
                PromptVersion = PromptVersion,
                Confidence = null,
                ConfidenceStatus = missingFields.Count == 0 ? "complete" : "partial",
                Assumptions = assumptions,
                MissingFields = missingFields,
                Nutrition = nutrition,
                RawResponse = rawText
            };
        }

        private static (string MimeType, string Base64Data) ParseImageDataUrl(string imageDataUrl)
        {
            var mimeType = "image/jpeg";
            var base64Data = imageDataUrl;
            if (!imageDataUrl.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                return (mimeType, base64Data);
            }

            var separator = imageDataUrl.IndexOf(',');
            if (separator <= 0 || separator == imageDataUrl.Length - 1)
            {
                throw new ArgumentException("Image data URL is invalid.", nameof(imageDataUrl));
            }

            mimeType = imageDataUrl[5..separator].Split(';')[0];
            base64Data = imageDataUrl[(separator + 1)..];
            return (mimeType, base64Data);
        }

        private static string ExtractText(JsonElement root)
        {
            if (!root.TryGetProperty("candidates", out var candidates) ||
                candidates.ValueKind != JsonValueKind.Array || candidates.GetArrayLength() == 0)
            {
                throw new ProviderException("provider_invalid_response", "Gemini provider returned no candidate.");
            }

            var candidate = candidates[0];
            if (!candidate.TryGetProperty("content", out var content) ||
                !content.TryGetProperty("parts", out var parts) ||
                parts.ValueKind != JsonValueKind.Array)
            {
                throw new ProviderException("provider_invalid_response", "Gemini provider returned no content.");
            }

            foreach (var part in parts.EnumerateArray())
            {
                if (part.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String)
                {
                    var value = text.GetString();
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        return value;
                    }
                }
            }

            throw new ProviderException("provider_invalid_response", "Gemini provider returned no text.");
        }

        private static string RemoveMarkdownFence(string text)
        {
            var trimmed = text.Trim();
            if (!trimmed.StartsWith("```", StringComparison.Ordinal))
            {
                return trimmed;
            }

            var firstNewLine = trimmed.IndexOf('\n');
            var lastFence = trimmed.LastIndexOf("```", StringComparison.Ordinal);
            if (firstNewLine < 0 || lastFence <= firstNewLine)
            {
                throw new ProviderException("provider_invalid_response", "Gemini provider returned an invalid response fence.");
            }

            return trimmed[(firstNewLine + 1)..lastFence].Trim();
        }

        private const string NutritionPrompt = """
You are an AI specialized in extracting nutrition information from food labels.

Return ONLY valid JSON. Do not include markdown or explanations.
Keep nutrition values exactly as written for the selected label basis. Do not multiply values by package size.
If a value is missing or not visible, return null.

Nutrition fields:
- energyKcal, carbohydrateG, sugarG, proteinG, fatG, saturatedFatG, fiberG, sodiumMg, cholesterolMg

Basis fields:
- basis: exactly one of per100, perServing, wholePack, unknown
- basisUnit: exactly one of g, ml, unknown
- servingSizeG, servingSizeMl, servingsPerContainer, netWeightG, netVolumeMl
- consumedBasis: always unknown for image extraction
- consumedAmountG, consumedAmountMl, consumedServings: always null for image extraction

If multiple tables exist, prefer per serving when clearly labelled; otherwise use per 100g or per 100ml.
Support Vietnamese and English labels.

JSON schema:
{
  "energyKcal": number | null,
  "carbohydrateG": number | null,
  "sugarG": number | null,
  "proteinG": number | null,
  "fatG": number | null,
  "saturatedFatG": number | null,
  "fiberG": number | null,
  "sodiumMg": number | null,
  "cholesterolMg": number | null,
  "basis": "per100" | "perServing" | "wholePack" | "unknown",
  "basisUnit": "g" | "ml" | "unknown",
  "servingSizeG": number | null,
  "servingSizeMl": number | null,
  "servingsPerContainer": number | null,
  "netWeightG": number | null,
  "netVolumeMl": number | null,
  "consumedBasis": "unknown",
  "consumedAmountG": null,
  "consumedAmountMl": null,
  "consumedServings": null
}
""";
    }
}
