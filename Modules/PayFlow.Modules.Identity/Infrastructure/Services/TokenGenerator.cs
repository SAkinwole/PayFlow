using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PayFlow.Modules.Identity.Application.DTOs;
using PayFlow.Modules.Identity.Application.Interfaces;

namespace PayFlow.Modules.Identity.Infrastructure.Services;

internal sealed class TokenGenerator : ITokenGenerator
{
    private readonly JwtSettings _settings;

    public TokenGenerator(IOptions<JwtSettings> options)
    {
        _settings = options.Value;
    }

    public TokenResponse GenerateTokens(Guid userId, string email, IReadOnlyCollection<string> roles)
    {
        var now = DateTimeOffset.UtcNow;

        var accessTokenExpiresAt = now.AddMinutes(
            _settings.AccessTokenExpirationMinutes);

        var refreshTokenExpiresAt = now.AddDays(
            _settings.RefreshTokenExpirationDays);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(ClaimTypes.Email, email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));

        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: accessTokenExpiresAt.UtcDateTime,
            signingCredentials: credentials);

        var accessToken = new JwtSecurityTokenHandler()
            .WriteToken(jwt);

        // Generate a cryptographically secure refresh token.
        var refreshTokenBytes = RandomNumberGenerator.GetBytes(64);

        var refreshToken = Convert.ToBase64String(refreshTokenBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');

        return new TokenResponse
        {
            AccessToken = accessToken,
            AccessTokenExpiresAtUtc = accessTokenExpiresAt,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAtUtc = refreshTokenExpiresAt
        };
    }
}
