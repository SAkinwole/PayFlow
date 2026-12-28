namespace PayFlow.Modules.Merchants.Application.Commands;

public sealed record RevokeMerchantCredentialResult(
    bool Succeeded,
    string? ErrorCode = null
);