using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Infrastructure;
using nutridet_ai_api.Repositories.IRepositories;
using nutridet_ai_api.Services.IService;
using System.Security.Claims;

namespace nutridet_ai_api.Controllers
{
    [ApiController]
    [Route("api")]
    [Route("api/v1")]
    public class AuthController : ApiControllerBase
    {
        private readonly IJwtService _jwtService;
        private readonly IUserService _userService;
        private readonly IUserReponsitory _userRepository;
        private readonly IAuditLogger _auditLogger;

        public AuthController(
            IJwtService jwtService,
            IUserService userService,
            IUserReponsitory userRepository,
            IAuditLogger auditLogger)
        {
            _jwtService = jwtService;
            _userService = userService;
            _userRepository = userRepository;
            _auditLogger = auditLogger;
        }

        [EnableRateLimiting("auth")]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var userCheck = await _userService.LoginAsync(request.Email, request.Password);
            if (userCheck.Result)
            {
                _auditLogger.Record("login", userCheck.User.UserId, "success");
                var token = _jwtService.GenerateToken(userCheck.User.UserId, userCheck.User.Role ?? "user");

                return Ok(new
                {
                    token = token
                });
            }

            _auditLogger.Record("login", null, "failure");
            return Error(
                StatusCodes.Status401Unauthorized,
                "unauthorized",
                "Email hoặc mật khẩu không đúng.");
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var result = await _userService.RegisterAsync(request.Email, request.Password, request.Name);
            if (!result.Result)
            {
                var statusCode = result.Code == "email_already_exists"
                    ? StatusCodes.Status409Conflict
                    : StatusCodes.Status400BadRequest;
                return Error(statusCode, result.Code, result.Message);
            }

            _auditLogger.Record("register", result.UserId, "success");
            return Ok(new
            {
                code = result.Code,
                message = result.Message,
                userId = result.UserId,
                traceId = HttpContext.TraceIdentifier
            });
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var userIdClaim = User.FindFirst("userId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
            {
                return UnauthorizedError("Authenticated user is invalid.");
            }

            if (!await _userService.ChangePasswordAsync(
                    userId,
                    request.CurrentPassword,
                    request.NewPassword))
            {
                return Error(
                    StatusCodes.Status422UnprocessableEntity,
                    "password_change_failed",
                    "Current password is incorrect.");
            }

            _auditLogger.Record("change_password", userId, "success");
            return Ok(new
            {
                code = "password_changed",
                message = "Password updated.",
                traceId = HttpContext.TraceIdentifier
            });
        }

        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userIdClaim = User.FindFirst("userId")?.Value;

            if (!int.TryParse(userIdClaim, out int userId) || userId <= 0)
            {
                return UnauthorizedError("Authenticated user is invalid.");
            }

            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null)
            {
                return NotFoundError("User was not found.");
            }

            return Ok(new UserProfileDto
            {
                UserId = user.UserId,
                Name = user.Name,
                Role = user.Role ?? User.FindFirst(ClaimTypes.Role)?.Value
            });
        }
    }
}
