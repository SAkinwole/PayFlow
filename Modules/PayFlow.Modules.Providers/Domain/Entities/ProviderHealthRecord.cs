using PayFlow.Modules.Providers.Domain.Enums;

namespace PayFlow.Modules.Providers.Domain.Entities;

public class ProviderHealthRecord
{
    public Guid Id { get; set; }
    public Guid ProviderId { get; set; }
    public EnvironmentType Environment { get; set; }
    public ProviderHealthStatus Status { get; set; }
    public DateTimeOffset CheckedAtUtc { get; set; }
    public int? ResponseTimeMs { get; set; }
    public string? FailureReason { get; set; }
}