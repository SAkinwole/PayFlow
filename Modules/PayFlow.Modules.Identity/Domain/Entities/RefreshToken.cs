namespace PayFlow.Modules.Identity.Domain.Entities;

public sealed class RefreshToken
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    // Never store the raw refresh token.
    public required string TokenHash { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset ExpiresAtUtc { get; set; }

    public DateTimeOffset? RevokedAtUtc { get; set; }

    public string? ReplacedByTokenHash { get; set; }

    // SQL Server concurrency token.
    public byte[] RowVersion { get; set; } = [];

    public bool IsRevoked => RevokedAtUtc.HasValue;

    public bool IsExpired =>
        DateTimeOffset.UtcNow >= ExpiresAtUtc;

    public bool IsActive => !IsRevoked && !IsExpired;
}