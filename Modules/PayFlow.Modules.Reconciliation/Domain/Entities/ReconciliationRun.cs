using PayFlow.Modules.Reconciliation.Domain.Enums;

namespace PayFlow.Modules.Reconciliation.Domain.Entities;

public class ReconciliationRun
{
    public Guid Id { get; set; }
    public Guid ProviderId { get; set; }
    public EnvironmentType Environment { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public ReconciliationStatus Status { get; set; }
    public int TotalRecords { get; set; }
    public int MatchedRecords { get; set; }
    public int UnmatchedRecords { get; set; }
    public DateTimeOffset StartedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public string? FailureReason { get; set; }
}