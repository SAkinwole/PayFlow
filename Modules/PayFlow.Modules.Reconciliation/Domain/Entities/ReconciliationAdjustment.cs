namespace PayFlow.Modules.Reconciliation.Domain.Entities;

public class ReconciliationAdjustment
{
    public Guid Id { get; set; }
    public Guid ReconciliationExceptionId { get; set; }
    public Guid? LedgerTransactionId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public Guid? ApprovedByUserId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}