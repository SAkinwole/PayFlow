namespace PayFlow.Modules.Identity.Application.Commands;

public sealed class RefreshTokenResult
{
    public bool Succeeded { get; init; }

    public string? AccessToken { get; init; }

    public DateTimeOffset? AccessTokenExpiresAtUtc { get; init; }

    public string? RefreshToken { get; init; }

    public DateTimeOffset? RefreshTokenExpiresAtUtc { get; init; }

    public string? ErrorMessage { get; init; }

    public static RefreshTokenResult Success(
        string accessToken,
        DateTimeOffset accessTokenExpiresAtUtc,
        string refreshToken,
        DateTimeOffset refreshTokenExpiresAtUtc)
    {
        return new RefreshTokenResult
        {
            Succeeded = true,
            AccessToken = accessToken,
            AccessTokenExpiresAtUtc = accessTokenExpiresAtUtc,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAtUtc = refreshTokenExpiresAtUtc
        };
    }

    public static RefreshTokenResult Failure(string errorMessage)
    {
        return new RefreshTokenResult
        {
            Succeeded = false,
            ErrorMessage = errorMessage
        };
    }
}