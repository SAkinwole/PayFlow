using Microsoft.EntityFrameworkCore;
using PayFlow.Modules.Identity.Application.Interfaces;
using PayFlow.Modules.Identity.Domain.Entities;

namespace PayFlow.Modules.Identity.Infrastructure.Persistence.Repositories;

internal sealed class RefreshTokenRepository(IdentityDbContext dbContext) : IRefreshTokenRepository
{
    public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        return await dbContext.RefreshTokens
            .SingleOrDefaultAsync(
                x => x.TokenHash == tokenHash,
                cancellationToken);
    }

    public async Task<bool> RotateAsync(RefreshToken currentToken, RefreshToken replacementToken,CancellationToken cancellationToken = default)
    {
        await dbContext.RefreshTokens.AddAsync(replacementToken, cancellationToken);

        try
        {
            // Both changes are committed together.
            await dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another request already modified the old token.
            return false;
        }
    }
}