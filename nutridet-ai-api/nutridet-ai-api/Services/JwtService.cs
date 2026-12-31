using Microsoft.IdentityModel.Tokens;
using nutridet_ai_api.Services.IService;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace nutridet_ai_api.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _config;
        private readonly IClock _clock;

        public JwtService(IConfiguration config, IClock clock)
        {
            _config = config;
            _clock = clock;
        }

        public string GenerateToken(int userId, string role)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim("userId", userId.ToString()),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                notBefore: _clock.UtcNow,
                expires: _clock.UtcNow.AddMinutes(Convert.ToInt32(_config["Jwt:ExpireMinutes"])),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
