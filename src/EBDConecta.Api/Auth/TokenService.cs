using EBDConecta.Domain.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace EBDConecta.Api.Auth;

public sealed class TokenService(IConfiguration configuration)
{
    public (string AccessToken, string RefreshToken) Create(User user, IReadOnlyCollection<ChurchMembership> memberships)
    {
        var signingKey = configuration["Jwt:SigningKey"]
            ?? throw new InvalidOperationException("Jwt:SigningKey não configurado.");
        var issuer = configuration["Jwt:Issuer"];
        var audience = configuration["Jwt:Audience"];

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new("name", user.DisplayName),
            new("membership_count", memberships.Count.ToString())
        };

        foreach (var membership in memberships.Where(x => x.IsActive))
        {
            claims.Add(new Claim("church_id", membership.ChurchId.ToString()));
            claims.Add(new Claim(ClaimTypes.Role, membership.Role.ToString()));
        }

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
        var refreshBytes = RandomNumberGenerator.GetBytes(64);
        var refreshToken = Convert.ToHexString(refreshBytes);

        return (accessToken, refreshToken);
    }

    public static string HashRefreshToken(string refreshToken)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
}
