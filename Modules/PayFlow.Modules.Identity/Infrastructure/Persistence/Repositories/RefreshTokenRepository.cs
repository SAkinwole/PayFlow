using Microsoft.EntityFrameworkCore;
using PayFlow.Modules.Identity.Application.Interfaces;
using PayFlow.Modules.Identity.Domain.Entities;

namespace PayFlow.Modules.Identity.Infrastructure.Persistence.Repositories;

internal sealed class RefreshTokenRepository(IdentityDbContext _dbContext) : IRefreshTokenRepository
{
    public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        return await _dbContext.RefreshTokens
            .SingleOrDefaultAsync(
                x => x.TokenHash == tokenHash,
                cancellationToken);
    }
    public async Task<bool> RotateAsync(RefreshToken currentToken, RefreshToken replacementToken, CancellationToken cancellationToken = default)
    {
        await _dbContext.RefreshTokens.AddAsync(replacementToken, cancellationToken);

        try
        {
            // Both changes are committed together.
            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another request already modified the old token.
            return false;
        }
    }
    public async Task<bool> RevokeAsync(string tokenHash, CancellationToken cancellationToken)
    {
        var refreshToken = await _dbContext.RefreshTokens.SingleOrDefaultAsync(
                                                    x => x.TokenHash == tokenHash,
                                                    cancellationToken);
        if (refreshToken is null || refreshToken.IsRevoked)
            return false;

        refreshToken.RevokedAtUtc = DateTimeOffset.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
    public async Task RevokeAllActiveForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;

        var activeTokens = await _dbContext.RefreshTokens
            .Where(x =>
                x.UserId == userId &&
                x.RevokedAtUtc == null &&
                x.ExpiresAtUtc > now)
            .ToListAsync(cancellationToken);

        if (activeTokens.Count == 0)
            return;

        foreach (var token in activeTokens)
        {
            token.RevokedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}