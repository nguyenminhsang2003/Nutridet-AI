using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Infrastructure
{
    public sealed class ApiValidationFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ModelState.IsValid)
            {
                return;
            }

            var details = context.ModelState
                .Where(entry => entry.Value?.Errors.Count > 0)
                .ToDictionary(
                    entry => entry.Key,
                    entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray());

            context.Result = new ObjectResult(new ApiErrorResponse
            {
                Code = "validation_failed",
                Message = "Request validation failed.",
                TraceId = context.HttpContext.TraceIdentifier,
                Details = details
            })
            {
                StatusCode = StatusCodes.Status400BadRequest
            };
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
