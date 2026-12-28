using PayFlow.Modules.Payments.Domain.Enums;

namespace PayFlow.Modules.Payments.Domain.Entities;

public class PaymentAttempt
{
    public Guid Id { get; set; }
    public Guid PaymentId { get; set; }
    public Guid ProviderId { get; set; }
    public string AttemptReference { get; set; } = null!;
    public string? ProviderTransactionReference { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = null!;
    public PaymentAttemptStatus Status { get; set; }
    public string? FailureCode { get; set; }
    public string? FailureMessage { get; set; }
    public string? CheckoutUrl { get; set; }
    public DateTimeOffset StartedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAtUtc { get; set; } = null!;
}