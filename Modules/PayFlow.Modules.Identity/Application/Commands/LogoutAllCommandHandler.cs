using PayFlow.Modules.Identity.Application.Interfaces;

namespace PayFlow.Modules.Identity.Application.Commands;

public class LogoutAllCommandHandler
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    public LogoutAllCommandHandler(IRefreshTokenRepository refreshTokenRepository)
    {
        _refreshTokenRepository = refreshTokenRepository;
    }
    public async Task<LogoutAllResult> Handle(LogoutAllCommand command, CancellationToken cancellationToken = default)
    {
        if (command.UserId == Guid.Empty)
            return new LogoutAllResult
            {
                Succeeded = false,
                Message = "User cannot be empty"
            };

        await _refreshTokenRepository.RevokeAllActiveForUserAsync(command.UserId, cancellationToken);

        return new LogoutAllResult
        {
            Succeeded = true,
            Message = "Logout All Completed Successfully"
        };
    }
}
