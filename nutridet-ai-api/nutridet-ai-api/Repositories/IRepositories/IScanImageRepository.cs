using Microsoft.EntityFrameworkCore.Storage;
using nutridet_ai_api.Models;

namespace nutridet_ai_api.Repositories.IRepositories
{
    public interface IScanImageRepository
    {
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task<ScanImage> CreateProcessingScanAsync(string imageUrl, int userId);
        Task UpdateAiExtractionAsync(int scanImageId, string rawResponse, string parsedNutritionJson, string provider, string model, string promptVersion, decimal? confidence, string confidenceStatus, string assumptionsJson, string missingFieldsJson);
        Task<ScanImage?> GetForNutritionConfirmationAsync(int scanImageId, int userId);
        Task<ScanImage?> GetForRetryAsync(int scanImageId, int userId);
        Task MarkRetryingAsync(int scanImageId, int userId);
        Task UpdateParsedNutritionAsync(
            int scanImageId,
            int userId,
            string parsedNutritionJson,
            string? confidenceStatus = "user_confirmed",
            string? assumptionsJson = null);
        Task MarkCompletedAsync(int scanImageId);
        Task MarkNeedsConfirmationAsync(int scanImageId);
        Task MarkRejectedAsync(int scanImageId, int userId);
        Task MarkFailedAsync(int scanImageId, string failureReason);
        Task<ScanImage?> GetInvokeAsync(int scanImageId, int userId);
        Task<bool> SoftDeleteAsync(int scanImageId, int userId);
        Task<(List<ScanImage> Items, int TotalItems)> GetAllScanImagesByUserIdAsync(int userId, DateTime? startDate, DateTime? endDate, int page, int pageSize);
    }
}

