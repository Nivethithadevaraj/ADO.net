using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentADO.Net.Security
{
    public static class JwtTokenGenerator
    {
        private static string? _key;
        private static string? _issuer;
        private static int _expireMinutes = 1440;

        public static void Init(IConfiguration config)
        {
            _key = config["Jwt:Key"];
            _issuer = config["Jwt:Issuer"] ?? "StudentAPI";
            if (int.TryParse(config["Jwt:ExpireMinutes"], out var m)) _expireMinutes = m;
        }

        public static string GenerateToken(int userId, string email, string role, string name)
        {
            if (string.IsNullOrEmpty(_key)) throw new InvalidOperationException("JWT key not initialized.");

            var keyBytes = Encoding.UTF8.GetBytes(_key!);
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, email),
                new Claim("userId", userId.ToString()),
                new Claim("role", role ?? ""),
                new Claim("name", name ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var creds = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: null,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_expireMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
