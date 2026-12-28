using PayFlow.Modules.Ledger.Domain.Enums;

namespace PayFlow.Modules.Ledger.Domain.Entities;

public class LedgerAccount
{
    public Guid Id { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public LedgerAccountType AccountType { get; set; }
    public Guid? MerchantId { get; set; }
    public string Currency { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;}