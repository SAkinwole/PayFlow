using PayFlow.Modules.Verification.Domain.Enums;

namespace PayFlow.Modules.Verification.Domain.Entities;

public class VerificationReview
{
    public Guid Id { get; set; }
    public Guid VerificationApplicationId { get; set; } 
    public Guid ReviewedByUserId { get; set; }
    public VerificationDecision Decision { get; set; }
    public string? Comments { get; set; }
    public DateTimeOffset ReviewedAtUtc { get; set; }
}
