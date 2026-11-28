using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RealEstate.Application.Common.Interfaces;

namespace RealEstate.Infrastructure.Persistence.Security;

public sealed class JwtTokenService(IConfiguration configuration) : IJwtTokenService
{
    public (string Token, DateTime ExpiresAt) CreateAccessToken(string userId, string email, string fullName, string role)
    {
        var settings = configuration.GetSection("JwtSettings");
        var secret = settings["SecretKey"] ?? throw new InvalidOperationException("JWT secret key is not configured.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(ClaimTypes.Name, fullName),
            new Claim(ClaimTypes.Role, role)
        };
        var expiresAt = DateTime.UtcNow.AddMinutes(double.Parse(settings["ExpiryMinutes"] ?? "120"));
        var jwt = new JwtSecurityToken(settings["Issuer"], settings["Audience"], claims,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return (new JwtSecurityTokenHandler().WriteToken(jwt), expiresAt);
    }
}
