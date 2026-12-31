using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json;
using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Infrastructure
{
    public static class ApiErrorResponseWriter
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public static Task WriteAsync(
            HttpContext context,
            int statusCode,
            string code,
            string message,
            object? details = null)
        {
            if (context.Response.HasStarted)
            {
                return Task.CompletedTask;
            }

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            return context.Response.WriteAsJsonAsync(new ApiErrorResponse
            {
                Code = code,
                Message = message,
                TraceId = context.TraceIdentifier,
                Details = details
            }, JsonOptions);
        }

        public static Dictionary<string, string[]> BuildValidationDetails(ModelStateDictionary modelState)
        {
            return modelState
                .Where(entry => entry.Value?.Errors.Count > 0)
                .ToDictionary(
                    entry => entry.Key,
                    entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray());
        }
    }
}
