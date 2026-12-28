using PayFlow.Modules.Reporting.Domain.Enums;

namespace PayFlow.Modules.Reporting.Domain.Entities;

public class ReportDefinition
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ReportType ReportType { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}