using PayFlow.Modules.Verification.Domain.Enums;

namespace PayFlow.Modules.Verification.Domain.Entities;

public class VerificationRequirement
{
    public Guid Id { get; set; }
    public DocumentType DocumentType { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
