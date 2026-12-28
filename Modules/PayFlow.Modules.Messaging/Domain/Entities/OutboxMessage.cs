using PayFlow.Modules.Messaging.Domain.Enums;

namespace PayFlow.Modules.Messaging.Domain.Entities;

public class OutboxMessage
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ProcessedAtUtc { get; set; }
    public int RetryCount { get; set; } = 0;
    public DateTimeOffset? NextRetryAtUtc { get; set; }
    public string? ErrorMessage { get; set; }
    public OutboxMessageStatus Status { get; set; } = OutboxMessageStatus.Pending;
}