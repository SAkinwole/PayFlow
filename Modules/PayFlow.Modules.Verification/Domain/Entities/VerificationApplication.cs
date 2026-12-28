using PayFlow.Modules.Verification.Domain.Enums;

namespace PayFlow.Modules.Verification.Domain.Entities;

public class VerificationApplication
{
    public Guid Id { get; set; }
    public Guid MerchantId { get; set; }
    public string ApplicationReference { get; set; } = null!;
    public VerificationStatus Status { get; set; }
    public DateTimeOffset? SubmittedAtUtc { get; set; } = null!;
    public Guid? ReviewedByUserId { get; set; } = null!;
    public DateTimeOffset? ReviewedAtUtc { get; set; } = null!;
    public string? RejectionReason { get; set; } = null!;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; } = null!;
}
