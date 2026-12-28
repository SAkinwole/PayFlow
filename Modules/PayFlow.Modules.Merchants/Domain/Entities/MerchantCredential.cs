using PayFlow.Modules.Merchants.Domain.Enums;

namespace PayFlow.Modules.Merchants.Domain.Entities;

public class MerchantCredential
{
    public Guid Id { get; set; }

    public Guid MerchantId { get; set; }

    public required string PublicKey { get; set; }

    public required string SecretKeyPrefix { get; set; }

    public required string SecretKeyHash { get; set; }

    public CredentialStatus Status { get; set; }

    public CredentialEnvironment Environment { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? LastUsedAtUtc { get; set; }

    public DateTimeOffset? RevokedAtUtc { get; set; }

    public Merchant Merchant { get; set; } = null!;
}
