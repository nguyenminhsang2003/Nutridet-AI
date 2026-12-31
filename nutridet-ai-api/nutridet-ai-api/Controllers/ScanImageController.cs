using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using nutridet_ai_api.Application;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Infrastructure;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Controllers
{
    [ApiController]
    [Route("api/scan-image")]
    [Route("api/v1/scan-image")]
    public class ScanImageController : ApiControllerBase
    {
        private readonly IApplicationFacade _applicationFacade;
        private readonly IScanImageStorageService _scanImageStorageService;
        private readonly IAuditLogger _auditLogger;

        public ScanImageController(
            IApplicationFacade applicationFacade,
            IScanImageStorageService scanImageStorageService,
            IAuditLogger auditLogger)
        {
            _applicationFacade = applicationFacade;
            _scanImageStorageService = scanImageStorageService;
            _auditLogger = auditLogger;
        }

        [Authorize]
        [EnableRateLimiting("upload")]
        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile? file, CancellationToken cancellationToken)
        {
            // Validate userId
            var userIdClaim = User.FindFirst("userId")?.Value;

            if (!int.TryParse(userIdClaim, out int userId) || userId <= 0)
            {
                return UnauthorizedError("Authenticated user is invalid.");
            }

            const long maxFileSize = 10 * 1024 * 1024;
            var allowedContentTypes = new[] { "image/jpeg", "image/png", "image/webp" };

            if (file == null || file.Length == 0)
            {
                return InvalidArgument("No file uploaded.");
            }

            if (file.Length > maxFileSize)
            {
                return InvalidArgument("Image must be 10 MB or smaller.");
            }

            if (string.IsNullOrWhiteSpace(file.ContentType) || !allowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
            {
                return InvalidArgument("Only JPEG, PNG and WEBP images are supported.");
            }

            await using var providerStream = file.OpenReadStream();
            using var memoryStream = new MemoryStream();
            await providerStream.CopyToAsync(memoryStream, cancellationToken);
            var imageBytes = memoryStream.ToArray();
            var base64String = Convert.ToBase64String(imageBytes);
            var imageDataString = $"data:{file.ContentType};base64,{base64String}";

            await using var imageStream = new MemoryStream(imageBytes, writable: false);
            var imageUrl = await _scanImageStorageService.SaveAsync(
                imageStream,
                file.ContentType,
                userId,
                cancellationToken);

            var result = await _applicationFacade.ScanFoodAsync(
                imageDataString,
                userId,
                cancellationToken,
                imageUrl);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("{scanImageId:int}/retry")]
        public async Task<IActionResult> Retry(int scanImageId, CancellationToken cancellationToken)
        {
            if (scanImageId <= 0)
            {
                return InvalidArgument("scanImageId is invalid.");
            }

            var userIdClaim = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                return UnauthorizedError("Authenticated user is invalid.");
            }

            try
            {
                return Ok(await _applicationFacade.RetryFailedScanAsync(
                    scanImageId,
                    userId,
                    cancellationToken));
            }
            catch (ArgumentException ex)
            {
                return InvalidArgument(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFoundError(ex.Message);
            }
            catch (DomainException ex)
            {
                return Error(StatusCodes.Status422UnprocessableEntity, ex.Code, ex.Message);
            }
        }

        [Authorize]
        [HttpPost("{scanImageId:int}/nutrition-confirmation")]
        public async Task<IActionResult> ConfirmNutrition(
            int scanImageId,
            [FromBody] NutritionConfirmationRequest request)
        {
            if (scanImageId <= 0)
            {
                return InvalidArgument("scanImageId is invalid.");
            }

            var userIdClaim = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                return UnauthorizedError("Authenticated user is invalid.");
            }

            try
            {
                var result = await _applicationFacade.ConfirmNutritionAsync(scanImageId, userId, request);
                _auditLogger.Record("scan_confirmation", userId, result.Status, new { scanImageId });
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return InvalidArgument(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFoundError(ex.Message);
            }
            catch (DomainException ex)
            {
                return Error(StatusCodes.Status422UnprocessableEntity, ex.Code, ex.Message);
            }
        }
    }
}
