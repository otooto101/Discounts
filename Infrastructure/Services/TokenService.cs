using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;

        public TokenService(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateJwtToken(ClaimsPrincipal userPrincipal)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 1. Core JWT Claims using standard names (sub, email, jti, iat)
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, userPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? ""),
                new Claim(JwtRegisteredClaimNames.Email, userPrincipal.FindFirst(ClaimTypes.Email)?.Value ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
            };

            // 2. FIXED: Find roles from the principal and write them as the short string "role"
            // This handles roles coming from the MVC Identity system (long URLs) 
            // and maps them to clean JWT roles.
            var roles = userPrincipal.Claims.Where(c => c.Type == "role" || c.Type == ClaimTypes.Role);
            foreach (var role in roles)
            {
                claims.Add(new Claim("role", role.Value));
            }

            // 3. Keep custom app IDs (MerchantId/CustomerId) while filtering out XML noise
            var appCustomClaims = userPrincipal.Claims.Where(c =>
                !c.Type.Contains("http://schemas") &&
                c.Type != "role" &&
                c.Type != JwtRegisteredClaimNames.Sub &&
                c.Type != JwtRegisteredClaimNames.Email);

            claims.AddRange(appCustomClaims);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}