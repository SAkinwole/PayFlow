namespace PayFlow.Modules.Providers.Domain.Entities;

public class PaymentProvider
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty; //E.g PAYSTACK, FLUTTERWAVE, MONNIFY
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; set; } = null!;
}
