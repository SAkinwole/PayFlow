namespace PayFlow.Modules.Merchants.Application.DTOs;

public sealed record MerchantCredentialResponse(
    Guid Id,
    string PublicKey,
    string SecretKeyPrefix,
    string Status,
    string Environment,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? LastUsedAtUtc,
    DateTimeOffset? RevokedAtUtc
);

public sealed record MerchantCredentialsResponse(
    IReadOnlyCollection<MerchantCredentialResponse> Credentials
);
