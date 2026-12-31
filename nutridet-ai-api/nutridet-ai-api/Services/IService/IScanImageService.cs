using Microsoft.AspNetCore.Mvc;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Models;

namespace nutridet_ai_api.Services.IService
{
    public interface IScanImageService
    {
        Task<HealthInvoiceDto> ScanImageAsync(
            string imageBase64,
            int userId,
            CancellationToken cancellationToken = default,
            string? imageUrl = null);
        Task<HealthInvoiceDto> ConfirmNutritionAsync(int scanImageId, int userId, NutritionConfirmationRequest request);
        Task<HealthInvoiceDetailDto?> GetInvokeAsync(int scanImageId, int userId);
        Task<PagedScanHistoryDto> GetAllInvokeAsync(int userId, DateTime? startDate, DateTime? endDate, int? page, int? pageSize);
        Task<HealthInvoiceDto> RetryFailedScanAsync(int scanImageId, int userId, CancellationToken cancellationToken = default);
    }
}
