namespace PayFlow.Modules.Payments.Domain.Entities;

public class PaymentFailure
{
    public Guid Id { get; set; }
    public Guid PaymentId { get; set; }
    public Guid? PaymentAttemptId { get; set; }
    public string? FailureCode { get; set; }
    public string FailureMessage { get; set; } = string.Empty;
    public string FailureSource { get; set; } = string.Empty;
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
