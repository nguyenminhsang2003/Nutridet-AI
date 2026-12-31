using Microsoft.AspNetCore.Mvc;
using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Infrastructure
{
    public static class ApiBehaviorConfiguration
    {
        public static void Configure(ApiBehaviorOptions options)
        {
            options.InvalidModelStateResponseFactory = context => new BadRequestObjectResult(
                new ApiErrorResponse
                {
                    Code = "validation_failed",
                    Message = "Request validation failed.",
                    TraceId = context.HttpContext.TraceIdentifier,
                    Details = ApiErrorResponseWriter.BuildValidationDetails(context.ModelState)
                });
        }
    }
}
