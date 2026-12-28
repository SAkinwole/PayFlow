using PayFlow.Modules.Messaging.Domain.Enums;

namespace PayFlow.Modules.Messaging.Domain.Entities;

public class InboxMessage
{
    public Guid Id { get; set; }
    public string ConsumerName { get; set; } = string.Empty;
    public Guid MessageId { get; set; }
    public DateTimeOffset ProcessedAtUtc { get; set; }
    public InboxMessageStatus Status { get; set; }
}