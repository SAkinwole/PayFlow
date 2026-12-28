namespace PayFlow.Modules.Merchants.Application.Queries;

public sealed record GetMerchantCredentialsQuery(
    Guid MerchantId
);