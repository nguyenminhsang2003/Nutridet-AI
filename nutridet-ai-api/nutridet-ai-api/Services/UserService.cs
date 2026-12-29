using Microsoft.AspNetCore.Identity;
using nutridet_ai_api.DTO;
using nutridet_ai_api.Repositories.IRepositories;
using nutridet_ai_api.Services.IService;

namespace nutridet_ai_api.Services
{
    public class UserService : IUserService
    {
        private readonly IUserReponsitory _userReponsitory;
        public UserService(IUserReponsitory userReponsitory)
        {
            _userReponsitory = userReponsitory;
        }
        public async Task<LoginResponse> LoginAsync(string email, string password)
        {
            var user = await _userReponsitory.GetUserForLoginAsync(email);
            if (user == null || string.IsNullOrWhiteSpace(user.Password))
            {
                return new LoginResponse { Result = false };
            }

            var passwordHasher = new PasswordHasher<object>();
            PasswordVerificationResult verification = PasswordVerificationResult.Failed;

            try
            {
                verification = passwordHasher.VerifyHashedPassword(
                    new object(),
                    user.Password,
                    password);
            }
            catch (FormatException)
            {
                // Existing legacy rows may still contain plaintext passwords.
            }

            if (verification == PasswordVerificationResult.Success)
            {
                return new LoginResponse { Result = true, User = user };
            }

            // Temporary migration path for existing plaintext rows.
            // Successful legacy login is immediately upgraded to a hash.
            if (user.Password == password)
            {
                user.Password = passwordHasher.HashPassword(new object(), password);
                await _userReponsitory.UpdatePasswordHashAsync(user.UserId, user.Password);
                return new LoginResponse { Result = true, User = user };
            }

            return new LoginResponse { Result = false };
        }
    }
}
