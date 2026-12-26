using PayFlow.API.Modules.Merchants.Domain.Enums;

namespace PayFlow.API.Modules.Merchants.Domain.Entities;

public class MerchantCredential
{
    public Guid Id { get; set; }
    public Guid MerchantId { get; set; }
    public required string PublicKey { get; set; }
    public required string SecretKeyPrefix { get; set; }
    public required string SecretKeyHash { get; set; }
    public CredentialEnvironment Environment { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? LastUsedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public Merchant Merchant { get; set; } = null!;
}