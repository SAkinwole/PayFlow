using PayFlow.Modules.Payments.Domain.Enums;

namespace PayFlow.Modules.Payments.Domain.Entities;

public class Payment
{
    public Guid Id { get; set; }
    public Guid MerchantId { get; set; }
    public string PaymentReference { get; set; } = null!;
    public string? MerchantReference { get; set; }
    public PaymentEnvironment Environment { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = null!;
    public string CustomerEmail { get; set; } = null!;
    public string? CustomerName { get; set; }
    public string? CustomerPhone { get; set; }
    public string? Description { get; set; }
    public PaymentStatus Status { get; set; }
    public Guid? SelectedProviderId { get; set; }
    public string? CheckoutUrl { get; set; }
    public string? IdempotencyKey { get; set; }
    public DateTimeOffset? ExpiresAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
}