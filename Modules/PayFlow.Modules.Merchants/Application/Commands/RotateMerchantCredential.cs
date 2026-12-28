namespace PayFlow.Modules.Merchants.Application.Commands;

public sealed record RotateMerchantCredential(
    Guid MerchantId,
    Guid CredentialId
);