using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using nutridet_ai_api.Models;

namespace nutridet_ai_api.Services
{
    public sealed class LegacyPasswordMigrationService
    {
        private readonly NutridetAiDbContext _context;
        private readonly PasswordHasher<object> _passwordHasher = new();

        public LegacyPasswordMigrationService(NutridetAiDbContext context)
        {
            _context = context;
        }

        public async Task<int> MigrateAsync(CancellationToken cancellationToken = default)
        {
            var users = await _context.Users
                .Where(user => user.Password != null)
                .ToListAsync(cancellationToken);

            var migratedCount = 0;
            foreach (var user in users)
            {
                if (string.IsNullOrWhiteSpace(user.Password))
                {
                    continue;
                }

                var verification = _passwordHasher.VerifyHashedPassword(
                    new object(),
                    user.Password,
                    user.Password);

                if (verification != PasswordVerificationResult.Failed)
                {
                    continue;
                }

                user.Password = _passwordHasher.HashPassword(new object(), user.Password);
                migratedCount++;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return migratedCount;
        }
    }
}
