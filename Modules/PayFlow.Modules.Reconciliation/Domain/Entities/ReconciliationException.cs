using PayFlow.Modules.Reconciliation.Domain.Enums;

namespace PayFlow.Modules.Reconciliation.Domain.Entities;

public class ReconciliationException
{
    public Guid Id { get; set; }
    public Guid ReconciliationRunId { get; set; }
    public Guid? ReconciliationRecordId { get; set; }
    public Guid? PaymentId { get; set; }
    public ReconciliationExceptionType ExceptionType { get; set; }
    public string Description { get; set; } = string.Empty;
    public ExceptionStatus Status { get; set; }
    public Guid? ResolvedByUserId { get; set; }
    public string? ResolutionNotes { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ResolvedAtUtc { get; set; }
}