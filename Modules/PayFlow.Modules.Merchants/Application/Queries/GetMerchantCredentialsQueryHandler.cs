using PayFlow.Modules.Merchants.Application.DTOs;
using PayFlow.Modules.Merchants.Application.Interfaces;

namespace PayFlow.Modules.Merchants.Application.Queries;

public sealed class GetMerchantCredentialsHandler(IMerchantCredentialRepository credentialRepository)
{
    public async Task<MerchantCredentialsResponse> HandleAsync(GetMerchantCredentialsQuery query, CancellationToken cancellationToken = default)
    {
        var credentials =
            await credentialRepository.GetByMerchantIdAsync(
                query.MerchantId,
                cancellationToken);

        var response = credentials
            .Select(credential => new MerchantCredentialResponse(
                credential.Id,
                credential.PublicKey,
                credential.SecretKeyPrefix,
                credential.Status.ToString(),
                credential.Environment.ToString(),
                credential.CreatedAtUtc,
                credential.LastUsedAtUtc,
                credential.RevokedAtUtc))
            .ToList();

        return new MerchantCredentialsResponse(response);
    }
}