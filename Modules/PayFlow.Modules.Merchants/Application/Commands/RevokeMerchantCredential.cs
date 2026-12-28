namespace PayFlow.Modules.Merchants.Application.Commands;

public sealed record RevokeMerchantCredential(
    Guid MerchantId,
    Guid CredentialId
);