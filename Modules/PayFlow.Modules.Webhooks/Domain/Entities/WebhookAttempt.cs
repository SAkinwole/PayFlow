namespace PayFlow.Modules.Webhooks.Domain.Entities;

public class WebhookAttempt
{
    public Guid Id { get; set; }
    public Guid WebhookDeliveryId { get; set; }
    public int AttemptNumber { get; set; }
    public int? ResponseCode { get; set; }
    public string? ResponseBody { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTimeOffset AttemptedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
}