using PayFlow.API.Modules.Merchants.Domain.Enums;

namespace PayFlow.API.Modules.Merchants.Domain.Entities;

public class Merchant
{
    public Guid Id { get; set; }
    public required string BusinessName { get; set; }
    public string? Description { get; set; }
    public required string OfficialEmail { get; set; }
    public required string OfficialPhone { get; set; }
    public required string BusinessAddress { get; set; }
    public MerchantStatus AccountStatus { get; set; } = MerchantStatus.Active;
    public bool SandboxAccessEnabled { get; set; }
    public ProductionOnboardingStatus ProductionOnboardingStatus { get; set; } = ProductionOnboardingStatus.NotSubmitted;
    public bool ProductionAccessEnabled { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
