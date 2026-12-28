namespace PayFlow.Modules.Routing.Domain.Entities;

public class RoutingDecision
{
    public Guid Id { get; set; }
    public Guid PaymentId { get; set; }
    public Guid ProviderId { get; set; }
    public Guid? RoutingProfileId { get; set; }
    public string DecisionReason { get; set; } = string.Empty;
    public int Priority { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}