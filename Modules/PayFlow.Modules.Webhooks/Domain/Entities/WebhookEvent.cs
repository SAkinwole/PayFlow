namespace PayFlow.Modules.Webhooks.Domain.Entities;

public class WebhookEvent
{
    public Guid Id { get; set; }
    public Guid MerchantId { get; set; }
    public Guid? PaymentId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}