using Microsoft.EntityFrameworkCore;
using nutridet_ai_api.Models;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Services
{
    public sealed class AccountProvisioningService
    {
        private readonly NutridetAiDbContext _context;
        private readonly IUserService _userService;
        private readonly IClock _clock;

        public AccountProvisioningService(
            NutridetAiDbContext context,
            IUserService userService,
            IClock clock)
        {
            _context = context;
            _userService = userService;
            _clock = clock;
        }

        public async Task<AccountProvisioningResult> CreateUserAsync(
            string email,
            string password,
            string? name,
            string? role,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return new AccountProvisioningResult
                {
                    Result = false,
                    Code = "invalid_argument",
                    Message = "Email and password are required."
                };
            }

            var normalizedEmail = email.Trim();
            var existing = await _context.Users
                .FirstOrDefaultAsync(user => user.Email == normalizedEmail, cancellationToken);
            if (existing != null)
            {
                return new AccountProvisioningResult
                {
                    Result = false,
                    Code = "email_already_exists",
                    Message = $"User '{normalizedEmail}' already exists.",
                    UserId = existing.UserId
                };
            }

            var user = new User
            {
                Email = normalizedEmail,
                Password = _userService.HashPassword(password),
                Name = name?.Trim(),
                Role = string.IsNullOrWhiteSpace(role) ? "user" : role.Trim(),
                CreatedAt = _clock.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            return new AccountProvisioningResult
            {
                Result = true,
                Code = "account_created",
                Message = $"Created user '{normalizedEmail}' with id {user.UserId}.",
                UserId = user.UserId
            };
        }
    }

    public sealed class AccountProvisioningResult
    {
        public bool Result { get; init; }
        public int UserId { get; init; }
        public string Code { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
    }
}
