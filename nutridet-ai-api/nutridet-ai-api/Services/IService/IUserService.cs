using nutridet_ai_api.DTO;

namespace nutridet_ai_api.Services.IService
{
    public interface IUserService
    {
        Task<LoginResponse> LoginAsync(string email, string password);
        Task<UserAccountResult> RegisterAsync(string email, string password, string? name);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        string HashPassword(string password);
    }
}
