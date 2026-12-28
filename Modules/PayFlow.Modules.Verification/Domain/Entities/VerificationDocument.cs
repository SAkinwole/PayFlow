using PayFlow.Modules.Verification.Domain.Enums;

namespace PayFlow.Modules.Verification.Domain.Entities;

public class VerificationDocument
{
    public Guid Id { get; set; }
    public Guid VerificationApplicationId { get; set; }
    public DocumentType DocumentType { get; set; }
    public string FileName { get; set; } = null!;
    public string StorageKey { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public long FileSize { get; set; }
    public DateTimeOffset UploadedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid UploadedByUserId { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Submitted;
}


