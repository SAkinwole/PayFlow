using PayFlow.Modules.Settlements.Domain.Enums;

namespace PayFlow.Modules.Settlements.Domain.Entities;

public class SettlementStatusHistory
{
    public Guid Id { get; set; }
    public Guid SettlementId { get; set; }
    public SettlementStatus? PreviousStatus { get; set; }
    public SettlementStatus NewStatus { get; set; }
    public DateTimeOffset ChangedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string? Reason { get; set; }
}