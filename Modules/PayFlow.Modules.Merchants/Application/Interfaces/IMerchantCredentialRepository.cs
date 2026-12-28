using PayFlow.Modules.Merchants.Domain.Entities;

namespace PayFlow.Modules.Merchants.Application.Interfaces;

public interface IMerchantCredentialRepository
{
    Task<MerchantCredential?> GetByIdAsync(Guid credentialId, Guid merchantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<MerchantCredential>> GetByMerchantIdAsync(Guid merchantId, CancellationToken cancellationToken = default);
    Task AddAsync(MerchantCredential credential, CancellationToken cancellationToken = default);
    Task<bool> RevokeCredentialAsync(Guid credentialId, Guid merchantId, CancellationToken cancellationToken = default);
}
