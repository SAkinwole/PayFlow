using PayFlow.Modules.Administration.Domain.Enums;

namespace PayFlow.Modules.Administration.Domain.Entities;

public class ApprovalRecord
{
    public Guid Id { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public Guid? RequestedByUserId { get; set; }
    public Guid ReviewedByUserId { get; set; }
    public ApprovalDecision Decision { get; set; }
    public string? Comments { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}