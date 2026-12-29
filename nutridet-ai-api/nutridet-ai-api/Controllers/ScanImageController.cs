using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nutridet_ai_api.Application;
using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Controllers
{
    [ApiController]
    [Route("api/scan-image")]
    [Route("api/v1/scan-image")]
    public class ScanImageController : ControllerBase
    {
        private readonly IApplicationFacade _applicationFacade;

        public ScanImageController(IApplicationFacade applicationFacade)
        {
            _applicationFacade = applicationFacade;
        }

        [Authorize]
        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            // Validate userId
            var userIdClaim = User.FindFirst("userId")?.Value;

            if (!int.TryParse(userIdClaim, out int userId) || userId <= 0)
            {
                return Unauthorized(new { message = "userId is invalid" });
            }

            const long maxFileSize = 10 * 1024 * 1024;
            var allowedContentTypes = new[] { "image/jpeg", "image/png", "image/webp" };

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "No file uploaded." });
            }

            if (file.Length > maxFileSize)
            {
                return BadRequest(new { message = "Image must be 10 MB or smaller." });
            }

            if (string.IsNullOrWhiteSpace(file.ContentType) || !allowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
            {
                return BadRequest(new { message = "Only JPEG, PNG and WEBP images are supported." });
            }

            // Convert file to base64 string
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            var fileBytes = memoryStream.ToArray();
            var base64String = Convert.ToBase64String(fileBytes);
            var imageDataString = $"data:{file.ContentType};base64,{base64String}";

            // Pass base64 string and userId to service
            var result = await _applicationFacade.ScanFoodAsync(imageDataString, userId);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("{scanImageId:int}/nutrition-confirmation")]
        public async Task<IActionResult> ConfirmNutrition(
            int scanImageId,
            [FromBody] NutritionConfirmationRequest request)
        {
            if (scanImageId <= 0)
            {
                return BadRequest(new { message = "scanImageId is invalid" });
            }

            var userIdClaim = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                return Unauthorized(new { message = "userId is invalid" });
            }

            try
            {
                var result = await _applicationFacade.ConfirmNutritionAsync(scanImageId, userId, request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return UnprocessableEntity(new { message = ex.Message });
            }
        }
    }
}
