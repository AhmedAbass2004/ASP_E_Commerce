using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace E_Commerce.Infrastructure.Identity.Services
{
    internal class IdentityTokenService : IIdentityTokenService
    {
        private readonly JwtSettings _jwtSettings;

        public IdentityTokenService(IOptions<JwtSettings> options)
        {
            _jwtSettings = options.Value;
        }

        public Result<string> CreateToken(
            string userId,
            string email,
            string userName,
            IEnumerable<string> roles
        )
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, userName),
            };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var keyString = _jwtSettings.SecretKey;

            if (string.IsNullOrEmpty(keyString))
                throw new InvalidOperationException("JWT Secret Key is not configured.");
            if (keyString.Length < 32)
                throw new InvalidOperationException(
                    "JWT Secret Key must be at least 32 characters long."
                );

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiresMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class JwtSettings
    {
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpiresMinutes { get; set; } = default!;
        public string SecretKey { get; set; } = default!;
    }
}
