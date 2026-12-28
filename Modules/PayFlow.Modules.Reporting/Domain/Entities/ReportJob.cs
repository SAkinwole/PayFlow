using PayFlow.Modules.Reporting.Domain.Enums;

namespace PayFlow.Modules.Reporting.Domain.Entities;

public class ReportJob
{
    public Guid Id { get; set; }
    public Guid MerchantId { get; set; }
    public Guid ReportDefinitionId { get; set; }
    public Guid RequestedByUserId { get; set; }
    public ReportFormat Format { get; set; }
    public string? FilterParameters { get; set; }
    public ReportJobStatus Status { get; set; }
    public string? StorageKey { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public DateTimeOffset? ExpiresAtUtc { get; set; }
}