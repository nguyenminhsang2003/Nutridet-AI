using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;


namespace nutridet_ai_api.Infrastructure
{
    public static class ApiAuthenticationEvents
    {
        public static Task OnChallenge(JwtBearerChallengeContext context)
        {
            context.HandleResponse();
            return ApiErrorResponseWriter.WriteAsync(
                context.HttpContext,
                StatusCodes.Status401Unauthorized,
                "unauthorized",
                "Authentication is required.");
        }

        public static Task OnForbidden(ForbiddenContext context)
        {
            return ApiErrorResponseWriter.WriteAsync(
                context.HttpContext,
                StatusCodes.Status403Forbidden,
                "forbidden",
                "You do not have permission to access this resource.");
        }
    }
}
