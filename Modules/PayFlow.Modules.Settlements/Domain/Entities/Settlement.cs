using PayFlow.Modules.Settlements.Domain.Enums;

namespace PayFlow.Modules.Settlements.Domain.Entities;

public class Settlement
{
    public Guid Id { get; set; }
    public Guid MerchantId { get; set; }
    public string SettlementReference { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public decimal GrossAmount { get; set; }
    public decimal PayFlowFees { get; set; }
    public decimal? ProviderFees { get; set; }
    public decimal AdjustmentAmount { get; set; }
    public decimal NetAmount { get; set; }
    public SettlementStatus Status { get; set; }
    public DateTimeOffset PeriodStartUtc { get; set; }
    public DateTimeOffset PeriodEndUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAtUtc { get; set; }
}
