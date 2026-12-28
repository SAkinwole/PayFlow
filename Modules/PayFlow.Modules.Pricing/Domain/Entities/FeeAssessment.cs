using PayFlow.Modules.Pricing.Domain.Enums;

namespace PayFlow.Modules.Pricing.Domain.Entities;

public class FeeAssessment
{
    public Guid Id { get; set; }
    public Guid PaymentId { get; set; }
    public Guid MerchantId { get; set; }
    public Guid FeePolicyId { get; set; }
    public decimal GrossAmount { get; set; }
    public decimal PercentageRate { get; set; }
    public decimal FeeAmount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public FeeAssessmentStatus Status { get; set; }
}