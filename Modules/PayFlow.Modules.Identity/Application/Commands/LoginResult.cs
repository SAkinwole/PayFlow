namespace PayFlow.Modules.Identity.Application.Commands;

public sealed class LoginResult
{
    public bool Succeeded { get; init; }

    public string? AccessToken { get; init; }

    public DateTimeOffset? AccessTokenExpiresAtUtc { get; init; }

    public string? RefreshToken { get; init; }

    public DateTimeOffset? RefreshTokenExpiresAtUtc { get; init; }

    public string? ErrorMessage { get; init; }

    public static LoginResult Success(
        string accessToken,
        DateTimeOffset accessTokenExpiresAtUtc,
        string refreshToken,
        DateTimeOffset refreshTokenExpiresAtUtc)
    {
        return new LoginResult
        {
            Succeeded = true,
            AccessToken = accessToken,
            AccessTokenExpiresAtUtc = accessTokenExpiresAtUtc,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAtUtc = refreshTokenExpiresAtUtc
        };
    }

    public static LoginResult Failure(string errorMessage)
    {
        return new LoginResult
        {
            Succeeded = false,
            ErrorMessage = errorMessage
        };
    }
}