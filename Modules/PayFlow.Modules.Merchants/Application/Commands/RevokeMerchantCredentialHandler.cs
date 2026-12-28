using PayFlow.Modules.Merchants.Application.Interfaces;
using PayFlow.Modules.Merchants.Domain.Enums;

namespace PayFlow.Modules.Merchants.Application.Commands;

public sealed class RevokeMerchantCredentialHandler(IMerchantCredentialRepository credentialRepository)
{
    public async Task<RevokeMerchantCredentialResult> HandleAsync(RevokeMerchantCredential command, CancellationToken cancellationToken = default)
    {
        var credential = await credentialRepository.GetByIdAsync(command.CredentialId, command.MerchantId, cancellationToken);

        if (credential is null)
        {
            return new RevokeMerchantCredentialResult(false, "credential_not_found");
        }

        if (credential.Status == CredentialStatus.Revoked)
        {
            return new RevokeMerchantCredentialResult(
                false,
                "credential_already_revoked");
        }

        var revoked = await credentialRepository.RevokeCredentialAsync(command.CredentialId, command.MerchantId, cancellationToken);

        if (!revoked)
        {
            return new RevokeMerchantCredentialResult(
                false,
                "credential_revocation_failed");
        }

        return new RevokeMerchantCredentialResult(true);
    }
}