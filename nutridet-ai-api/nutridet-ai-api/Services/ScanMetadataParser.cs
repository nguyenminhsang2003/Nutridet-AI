using System.Text.Json;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Models;

namespace nutridet_ai_api.Services
{
    public static class ScanMetadataParser
    {
        public static ScanProcessingStatusDto ToProcessingStatus(ScanImage scan)
        {
            return new ScanProcessingStatusDto
            {
                Status = scan.Status,
                FailureReason = scan.Status == ScanStatuses.Failed
                    ? ScanFailureReason.ToClientMessage(new ScanProcessingException(scan.FailureReason))
                    : null,
                AiProvider = scan.AiProvider,
                AiModel = scan.AiModel,
                PromptVersion = scan.PromptVersion,
                AiConfidence = scan.AiConfidence,
                ConfidenceStatus = scan.ConfidenceStatus,
                MissingFields = DeserializeList(scan.MissingFieldsJson),
                Assumptions = DeserializeList(scan.AssumptionsJson)
            };
        }

        private static List<string> DeserializeList(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<string>();
            }

            try
            {
                return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            }
            catch (JsonException)
            {
                return new List<string>();
            }
        }
    }
}
