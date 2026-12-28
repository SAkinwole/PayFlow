namespace PayFlow.Modules.Webhooks.Domain.Entities;

public class WebhookEndpoint
{
    public Guid Id { get; set; }
    public Guid MerchantId { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public string? SecretHash { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; }
}
