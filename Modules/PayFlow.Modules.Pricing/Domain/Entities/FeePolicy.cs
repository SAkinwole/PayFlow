namespace PayFlow.Modules.Pricing.Domain.Entities;

public class FeePolicy
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal PercentageRate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset EffectiveFromUtc { get; set; }
    public DateTimeOffset? EffectiveToUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}