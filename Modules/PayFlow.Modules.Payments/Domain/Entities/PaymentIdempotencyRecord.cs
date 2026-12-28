using PayFlow.Modules.Payments.Domain.Enums;

namespace PayFlow.Modules.Payments.Domain.Entities;

public class PaymentIdempotencyRecord
{
    public Guid Id { get; set; }
    public Guid MerchantId { get; set; }
    public EnvironmentType Environment { get; set; }
    public string IdempotencyKey { get; set; } = string.Empty;
    public string RequestHash { get; set; } = string.Empty;
    public Guid? PaymentId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ExpiresAtUtc { get; set; }
}