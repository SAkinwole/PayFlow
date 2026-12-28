using PayFlow.Modules.Settlements.Domain.Enums;

namespace PayFlow.Modules.Settlements.Domain.Entities;

public class SettlementPayout
{
    public Guid Id { get; set; }
    public Guid SettlementId { get; set; }
    public string PayoutReference { get; set; } = string.Empty;
    public string? DestinationReference { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public PayoutStatus Status { get; set; }
    public string? ProviderReference { get; set; }
    public DateTimeOffset InitiatedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public string? FailureReason { get; set; }
}