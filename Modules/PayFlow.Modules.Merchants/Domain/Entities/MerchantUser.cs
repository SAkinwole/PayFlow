using PayFlow.Modules.Merchants.Domain.Enums;

namespace PayFlow.Modules.Merchants.Domain.Entities;

public class MerchantUser
{
    public Guid Id { get; set; }

    public Guid MerchantId { get; set; }

    // References Identity's user ID.
    public Guid UserId { get; set; }

    public MerchantUserRole Role { get; set; }

    public MembershipStatus Status { get; set; } = MembershipStatus.Active;

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? UpdatedAtUtc { get; set; }

    public Merchant Merchant { get; set; } = null!;
}
