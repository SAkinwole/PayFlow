namespace PayFlow.Modules.Identity.Application.DTOs;

public sealed class TokenResponse
{
    public required string AccessToken { get; init; }

    public required DateTimeOffset AccessTokenExpiresAtUtc { get; init; }

    public required string RefreshToken { get; init; }

    public required DateTimeOffset RefreshTokenExpiresAtUtc { get; init; }
}