using PayFlow.Modules.Ledger.Domain.Enums;

namespace PayFlow.Modules.Ledger.Domain.Entities;

public class LedgerTransaction
{
    public Guid Id { get; set; }
    public string TransactionReference { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty;
    public Guid SourceId { get; set; }
    public string? Description { get; set; }
    public string Currency { get; set; } = string.Empty;
    public LedgerTransactionStatus Status { get; set; }
    public DateTimeOffset? PostedAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}