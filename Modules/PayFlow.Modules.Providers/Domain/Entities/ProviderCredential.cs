using System.Net;

namespace PayFlow.Modules.Providers.Domain.Entities;

public class ProviderCredential
{
    public Guid Id { get; set; }
    public Guid ProviderConfigurationId { get; set; }
    public string CredentialName { get; set; } = null!;
    public string EncryptedValue { get; set; } = null!;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? RotatedAtUtc { get; set; } = null!;
    public DateTimeOffset? RevokedAtUtc { get; set; } = null!;
}
