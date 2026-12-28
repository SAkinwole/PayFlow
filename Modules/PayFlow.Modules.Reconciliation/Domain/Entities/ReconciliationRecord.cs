namespace PayFlow.Modules.Reconciliation.Domain.Entities;

public class ReconciliationRecord
{
    public Guid Id { get; set; }
    public Guid ReconciliationRunId { get; set; }
    public string ProviderTransactionReference { get; set; } = string.Empty;
    public string? ProviderPaymentReference { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string ProviderStatus { get; set; } = string.Empty;
    public DateTimeOffset TransactionDateUtc { get; set; }
    public string? RawRecord { get; set; }
}