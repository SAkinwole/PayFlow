using PayFlow.Modules.Webhooks.Domain.Enums;

namespace PayFlow.Modules.Webhooks.Domain.Entities;

public class InboundWebhookReceipt
{
   public Guid Id { get; set; }
    public Guid ProviderId { get; set; }
    public string ProviderEventReference { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public string? Signature { get; set; }  
    public bool SignatureVerified { get; set; }
    public WebhookProcessingStatus ProcessingStatus { get; set; }
    public DateTimeOffset ReceivedAtUtc { get; set; }
    public DateTimeOffset? ProcessedAtUtc { get; set; }
    public string? FailureReason { get; set; }
}
