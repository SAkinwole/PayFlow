using PayFlow.Modules.Providers.Domain.Enums;

namespace PayFlow.Modules.Providers.Domain.Entities;

public class MerchantProviderConfiguration
{
    public Guid Id { get; set; }
    public Guid MerchantId { get; set; }
    public Guid ProviderId { get; set; }
    public EnvironmentType Environment { get; set; }
    public bool IsEnabled { get; set; } = true;
    public int Priority { get; set; } = 0;
    public bool IsDefault { get; set; } = false;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; } = null!;
}