using PayFlow.Modules.Merchants.Application.Interfaces;
using PayFlow.Modules.Merchants.Domain.Entities;
using PayFlow.Modules.Merchants.Domain.Enums;

namespace PayFlow.Modules.Merchants.Application.Commands;

public sealed class RotateMerchantCredentialHandler(IMerchantCredentialRepository credentialRepository, IApiCredentialGenerator credentialGenerator)
{
    public async Task<RotateMerchantCredentialResult?> HandleAsync(RotateMerchantCredential command, CancellationToken cancellationToken = default)
    {
        // Find the credential and verify merchant ownership.
        var existingCredential = await credentialRepository.GetByIdAsync(command.CredentialId, command.MerchantId, cancellationToken);

        if (existingCredential is null)
        {
            return null;
        }

        // Only active credentials can be rotated.
        if (existingCredential.Status != CredentialStatus.Active)
        {
            return null;
        }

        // Generate a new credential pair.
        var generatedCredential = credentialGenerator.GenerateSandboxCredentials();

        var newCredential = new MerchantCredential
        {
            Id = Guid.NewGuid(),
            MerchantId = command.MerchantId,
            PublicKey = generatedCredential.PublicKey,
            SecretKeyPrefix = generatedCredential.SecretKeyPrefix,
            SecretKeyHash = generatedCredential.SecretKeyHash,
            Status = CredentialStatus.Active,
            Environment = existingCredential.Environment,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        // Persist the new credential.
        await credentialRepository.AddAsync(newCredential, cancellationToken);

        // Return the plaintext secret only once.
        return new RotateMerchantCredentialResult(
            newCredential.Id,
            generatedCredential.PublicKey,
            generatedCredential.SecretKey,
            generatedCredential.SecretKeyPrefix,
            newCredential.Environment.ToString());
    }
}