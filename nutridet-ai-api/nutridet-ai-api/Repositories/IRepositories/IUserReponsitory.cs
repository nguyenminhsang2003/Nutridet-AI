using nutridet_ai_api.Models;

namespace nutridet_ai_api.Repositories.IRepositories
{
    public interface IUserReponsitory
    {
        Task<User?> GetUserByIdAsync(int userId);
        Task<User?> GetUserForLoginAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task<User> AddUserAsync(string email, string passwordHash, string? name, string? role);
        Task UpdatePasswordHashAsync(int userId, string passwordHash);
    }
}
