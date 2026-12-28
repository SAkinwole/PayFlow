
using PayFlow.Modules.Merchants.Domain.Enums;

namespace PayFlow.Modules.Merchants.Domain.Entities;

public class Merchant
{
    public Guid Id { get; set; }

    public required string BusinessName { get; set; }

    public string? Description { get; set; }

    public required string OfficialEmail { get; set; }

    public required string OfficialPhone { get; set; }

    public required string BusinessAddress { get; set; }

    public MerchantStatus AccountStatus { get; set; } = MerchantStatus.Active;

    public bool SandboxAccessEnabled { get; set; } = true;

    public ProductionOnboardingStatus ProductionOnboardingStatus { get; set; } = ProductionOnboardingStatus.NotSubmitted;

    public bool ProductionAccessEnabled { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset? UpdatedAtUtc { get; set; }

    public ICollection<MerchantUser> Users { get; set; } = new List<MerchantUser>();

    public ICollection<MerchantCredential> Credentials { get; set; } = new List<MerchantCredential>();
}
