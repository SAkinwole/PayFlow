using PayFlow.Modules.Reconciliation.Domain.Enums;

namespace PayFlow.Modules.Reconciliation.Domain.Entities;

public class ReconciliationMatch
{
    public Guid Id { get; set; }
    public Guid ReconciliationRecordId { get; set; }
    public Guid PaymentId { get; set; }
    public ReconciliationMatchType MatchType { get; set; }
    public DateTimeOffset MatchedAtUtc { get; set; }
}