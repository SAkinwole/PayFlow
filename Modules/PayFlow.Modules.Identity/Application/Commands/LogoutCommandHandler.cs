using PayFlow.Modules.Identity.Application.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace PayFlow.Modules.Identity.Application.Commands;

public sealed class LogoutCommandHandler
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public LogoutCommandHandler(IRefreshTokenRepository refreshTokenRepository)
    {
        _refreshTokenRepository = refreshTokenRepository;
    }

    public async Task<LogoutResult> Handle(LogoutCommand command, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.RefreshToken))
            return LogoutResult.Success();

        var tokenHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(command.RefreshToken)));

        await _refreshTokenRepository.RevokeAsync(
            tokenHash,
            cancellationToken);

        return LogoutResult.Success();
    }
}