namespace PayFlow.Modules.Settlements.Domain.Entities;

public class SettlementItem
{
    public Guid Id { get; set; }
    public Guid SettlementId { get; set; }
    public Guid PaymentId { get; set; }
    public Guid? LedgerTransactionId { get; set; }
    public decimal GrossAmount { get; set; }
    public decimal FeeAmount { get; set; }
    public decimal NetAmount { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}