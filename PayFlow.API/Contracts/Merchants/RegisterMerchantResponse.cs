namespace PayFlow.API.Contracts.Merchants;

public sealed record RegisterMerchantResponse(
    Guid MerchantId,
    Guid UserId,
    string BusinessName,
    string PublicKey,
    string SecretKey);