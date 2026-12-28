using PayFlow.Modules.Ledger.Domain.Enums;

namespace PayFlow.Modules.Ledger.Domain.Entities;

public class LedgerEntry
{
    public Guid Id { get; set; }
    public Guid LedgerTransactionId { get; set; }
    public Guid LedgerAccountId { get; set; }
    public LedgerEntryType EntryType { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}