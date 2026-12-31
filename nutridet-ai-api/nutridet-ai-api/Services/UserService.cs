using Microsoft.AspNetCore.Identity;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Repositories.IRepositories;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Services
{
    public class UserService : IUserService
    {
        private readonly IUserReponsitory _userReponsitory;
        private readonly PasswordHasher<object> _passwordHasher = new();

        public UserService(IUserReponsitory userReponsitory)
        {
            _userReponsitory = userReponsitory;
        }

        public async Task<LoginResponse> LoginAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return new LoginResponse { Result = false };
            }

            var user = await _userReponsitory.GetUserForLoginAsync(email.Trim());
            if (user == null || string.IsNullOrWhiteSpace(user.Password))
            {
                return new LoginResponse { Result = false };
            }

            PasswordVerificationResult verification;
            try
            {
                verification = _passwordHasher.VerifyHashedPassword(
                    new object(),
                    user.Password,
                    password);
            }
            catch (FormatException)
            {
                verification = PasswordVerificationResult.Failed;
            }

            if (verification is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded)
            {
                if (verification == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    var upgradedHash = _passwordHasher.HashPassword(new object(), password);
                    await _userReponsitory.UpdatePasswordHashAsync(user.UserId, upgradedHash);
                    user.Password = upgradedHash;
                }

                return new LoginResponse { Result = true, User = user };
            }

            // Plaintext values are intentionally not accepted. Existing legacy rows
            // must be migrated explicitly before users can log in again.
            return new LoginResponse { Result = false };
        }

        public async Task<UserAccountResult> RegisterAsync(string email, string password, string? name)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return new UserAccountResult
                {
                    Result = false,
                    Code = "invalid_argument",
                    Message = "Email and password are required."
                };
            }

            var normalizedEmail = email.Trim();
            if (await _userReponsitory.EmailExistsAsync(normalizedEmail))
            {
                return new UserAccountResult
                {
                    Result = false,
                    Code = "email_already_exists",
                    Message = "This email is already registered."
                };
            }

            var user = await _userReponsitory.AddUserAsync(
                normalizedEmail,
                HashPassword(password),
                name?.Trim(),
                "user");

            return new UserAccountResult
            {
                Result = true,
                UserId = user.UserId,
                Code = "account_created",
                Message = "Account created."
            };
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            if (userId <= 0 || string.IsNullOrWhiteSpace(currentPassword) || string.IsNullOrWhiteSpace(newPassword))
            {
                return false;
            }

            var user = await _userReponsitory.GetUserByIdAsync(userId);
            if (user == null || string.IsNullOrWhiteSpace(user.Password))
            {
                return false;
            }

            PasswordVerificationResult verification;
            try
            {
                verification = _passwordHasher.VerifyHashedPassword(new object(), user.Password, currentPassword);
            }
            catch (FormatException)
            {
                verification = PasswordVerificationResult.Failed;
            }

            if (verification == PasswordVerificationResult.Failed)
            {
                return false;
            }

            await _userReponsitory.UpdatePasswordHashAsync(userId, HashPassword(newPassword));
            return true;
        }

        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password is required.", nameof(password));
            }

            return _passwordHasher.HashPassword(new object(), password);
        }
    }
}
