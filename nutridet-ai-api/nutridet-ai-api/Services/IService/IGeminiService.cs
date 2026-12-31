using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Services.IService
{
    public interface IGeminiService
    {
        Task<AiExtractionResultDto> GenerateAsync(
            string imageDataUrl,
            CancellationToken cancellationToken = default);
    }
}
