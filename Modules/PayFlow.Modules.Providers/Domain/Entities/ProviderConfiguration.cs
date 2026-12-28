using PayFlow.Modules.Providers.Domain.Enums;

namespace PayFlow.Modules.Providers.Domain.Entities;

public class ProviderConfiguration
{
    public Guid Id { get; set; }
    public Guid ProviderId { get; set; }
    public EnvironmentType Environment { get; set; }
    public string BaseUrl { get; set; } = null!;
    public bool IsEnabled { get; set; } = true;
    public int TimeoutSeconds { get; set; } = 30;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; } = null!;
}
