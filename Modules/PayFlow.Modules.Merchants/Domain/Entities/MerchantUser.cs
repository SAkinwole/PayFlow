using PayFlow.Modules.Merchants.Domain.Enums;

namespace PayFlow.Modules.Merchants.Domain.Entities;
public class MerchantUser
{
    public Guid Id { get; set; }
    public Guid MerchantId { get; set; }
    public Guid UserId { get; set; }
    public MerchantUserRole Role { get; set; }
    public MembershipStatus Status { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; } = null!;
}
