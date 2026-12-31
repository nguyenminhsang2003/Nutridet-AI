using System.Security.Claims;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Services
{
    public sealed class CurrentUserContext : ICurrentUserContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int UserId
        {
            get
            {
                var value = _httpContextAccessor.HttpContext?.User.FindFirst("userId")?.Value;
                return int.TryParse(value, out var userId) && userId > 0
                    ? userId
                    : throw new UnauthorizedAccessException("Authenticated user is invalid.");
            }
        }
    }
}
