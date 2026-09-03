using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SemigroupApp.Application.Common.Interfaces;

namespace SemigroupApp.Infrastructure.Authentication;

public sealed class JwtService(
    IConfiguration configuration) : IJwtService
{
    public string GenerateAccessToken(int userId, string email,
        string role)
    {
        var jwtSection = configuration.GetSection("Jwt");

        var key = jwtSection["Key"]
            ?? throw new InvalidOperationException("JWT Key is missing.");

        var issuer = jwtSection["Issuer"]
            ?? throw new InvalidOperationException("JWT Issuer is missing.");

        var audience = jwtSection["Audience"]
            ?? throw new InvalidOperationException("JWT Audience is missing.");

        var expirationMinutes =
            int.Parse(
                jwtSection["AccessTokenExpirationMinutes"] ?? "60");

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(
                JwtRegisteredClaimNames.Email,
                email),
            new Claim(
                ClaimTypes.NameIdentifier,
                userId.ToString()),
            new Claim(
                ClaimTypes.Email,
                email),
            new Claim( ClaimTypes.Role, role)
        };

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key));

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}