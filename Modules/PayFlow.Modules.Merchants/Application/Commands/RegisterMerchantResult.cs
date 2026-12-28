namespace PayFlow.Modules.Merchants.Application.Commands;

public sealed class RegisterMerchantResult
{
    public bool Succeeded { get; init; }

    public string? ErrorCode { get; init; }

    public Guid? MerchantId { get; init; }

    public Guid? UserId { get; init; }

    public string? BusinessName { get; init; }

    public string? PublicKey { get; init; }

    public string? SecretKey { get; init; }

    public IReadOnlyCollection<string> Errors { get; init; }
        = Array.Empty<string>();

    public static RegisterMerchantResult Success(
        Guid merchantId,
        Guid userId,
        string businessName,
        string publicKey,
        string secretKey)
    {
        return new RegisterMerchantResult
        {
            Succeeded = true,
            MerchantId = merchantId,
            UserId = userId,
            BusinessName = businessName,
            PublicKey = publicKey,
            SecretKey = secretKey
        };
    }

    public static RegisterMerchantResult Failure(
        IEnumerable<string> errors,
        string errorCode = "validation_error")
    {
        return new RegisterMerchantResult
        {
            Succeeded = false,
            ErrorCode = errorCode,
            Errors = errors.ToArray()
        };
    }
}