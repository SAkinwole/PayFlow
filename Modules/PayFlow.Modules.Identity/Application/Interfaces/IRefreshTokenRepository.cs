using PayFlow.Modules.Identity.Domain.Entities;

namespace PayFlow.Modules.Identity.Application.Interfaces;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task<bool> RotateAsync(RefreshToken currentToken, RefreshToken replacementToken, CancellationToken cancellationToken = default);
    Task<bool> RevokeAsync(string tokenHash, CancellationToken cancellationToken);
    Task RevokeAllActiveForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}