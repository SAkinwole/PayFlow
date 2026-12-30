using System.Security.Cryptography;
using System.Text;
using PayFlow.Modules.Identity.Application.Interfaces;
using PayFlow.Modules.Identity.Contracts;
using PayFlow.Modules.Identity.Domain.Entities;

namespace PayFlow.Modules.Identity.Application.Commands;

public sealed class RefreshTokenCommandHandler
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserAccountService _userAccountService;
    private readonly ITokenGenerator _tokenGenerator;

    public RefreshTokenCommandHandler(IRefreshTokenRepository refreshTokenRepository, IUserAccountService userAccountService, ITokenGenerator tokenGenerator)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _userAccountService = userAccountService;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<RefreshTokenResult> HandleAsync(RefreshTokenCommand command, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.RefreshToken))
        {
            return RefreshTokenResult.Failure(
                "Refresh token is required.");
        }

        cancellationToken.ThrowIfCancellationRequested();

        var tokenHash = HashToken(command.RefreshToken);

        var currentToken =
            await _refreshTokenRepository.GetByTokenHashAsync(
                tokenHash,
                cancellationToken);

        if (currentToken is null || !currentToken.IsActive)
        {
            return RefreshTokenResult.Failure(
                "Invalid or expired refresh token.");
        }

        var user = await _userAccountService.GetUserForTokenAsync(
            currentToken.UserId,
            cancellationToken);

        if (user is null || !user.IsActive)
        {
            return RefreshTokenResult.Failure(
                "User account is unavailable.");
        }

        var tokens = _tokenGenerator.GenerateTokens(
            user.UserId,
            user.Email,
            user.Roles.ToList());

        var newTokenHash = HashToken(tokens.RefreshToken);

        var now = DateTimeOffset.UtcNow;

        currentToken.RevokedAtUtc = now;
        currentToken.ReplacedByTokenHash = newTokenHash;


        var replacementToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.UserId,
            TokenHash = newTokenHash,
            CreatedAtUtc = now,
            ExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc
        };

        var rotationSucceeded =
            await _refreshTokenRepository.RotateAsync(
                currentToken,
                replacementToken,
                cancellationToken);

        if (!rotationSucceeded)
        {
            return RefreshTokenResult.Failure(
                "Refresh token has already been used or revoked.");
        }

        return RefreshTokenResult.Success(
            tokens.AccessToken,
            tokens.AccessTokenExpiresAtUtc,
            tokens.RefreshToken,
            tokens.RefreshTokenExpiresAtUtc);
    }

    private static string HashToken(string token)
    {
        var hash = SHA256.HashData(
            Encoding.UTF8.GetBytes(token));

        return Convert.ToHexString(hash);
    }
}