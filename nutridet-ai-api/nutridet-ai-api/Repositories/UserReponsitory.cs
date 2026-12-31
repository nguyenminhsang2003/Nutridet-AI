using Microsoft.EntityFrameworkCore;
using nutridet_ai_api.Models;
using nutridet_ai_api.Repositories.IRepositories;

namespace nutridet_ai_api.Repositories
{
    public class UserReponsitory : IUserReponsitory
    {
        private readonly NutridetAiDbContext _context;
        public UserReponsitory(NutridetAiDbContext context)
        {
            _context = context;
        }
        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<User?> GetUserForLoginAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<User> AddUserAsync(string email, string passwordHash, string? name, string? role)
        {
            var user = new User
            {
                Email = email,
                Password = passwordHash,
                Name = name,
                Role = role ?? "user"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task UpdatePasswordHashAsync(int userId, string passwordHash)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
            {
                return;
            }

            user.Password = passwordHash;
            await _context.SaveChangesAsync();
        }
    }
}
