using Microsoft.AspNetCore.Mvc;
using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Infrastructure
{
    public abstract class ApiControllerBase : ControllerBase
    {
        protected IActionResult Error(int statusCode, string code, string message, object? details = null)
        {
            return StatusCode(statusCode, new ApiErrorResponse
            {
                Code = code,
                Message = message,
                TraceId = HttpContext.TraceIdentifier,
                Details = details
            });
        }

        protected IActionResult InvalidArgument(string message)
        {
            return Error(StatusCodes.Status400BadRequest, "invalid_argument", message);
        }

        protected IActionResult UnauthorizedError(string message = "Authentication is required.")
        {
            return Error(StatusCodes.Status401Unauthorized, "unauthorized", message);
        }

        protected IActionResult NotFoundError(string message)
        {
            return Error(StatusCodes.Status404NotFound, "not_found", message);
        }
    }
}
