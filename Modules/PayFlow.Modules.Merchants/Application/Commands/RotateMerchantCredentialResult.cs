namespace PayFlow.Modules.Merchants.Application.Commands;

public sealed record RotateMerchantCredentialResult(
    Guid CredentialId,
    string PublicKey,
    string SecretKey,
    string SecretKeyPrefix,
    string Environment
);