namespace PayFlow.Modules.Routing.Domain.Entities;

public class RoutingRule
{
    public Guid Id { get; set; }
    public Guid RoutingProfileId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Priority { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; } = null!;
}