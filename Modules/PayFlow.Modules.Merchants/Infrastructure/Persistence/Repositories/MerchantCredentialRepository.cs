using Microsoft.EntityFrameworkCore;
using PayFlow.Modules.Merchants.Application.Interfaces;
using PayFlow.Modules.Merchants.Domain.Entities;
using PayFlow.Modules.Merchants.Domain.Enums;

namespace PayFlow.Modules.Merchants.Infrastructure.Persistence.Repositories;

internal class MerchantCredentialRepository : IMerchantCredentialRepository
{
    private readonly MerchantsDbContext _dbContext;
    public MerchantCredentialRepository(MerchantsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<MerchantCredential?> GetByIdAsync(Guid credentialId, Guid merchantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.MerchantCredentials
            .FirstOrDefaultAsync(
                x => x.Id == credentialId &&
                     x.MerchantId == merchantId,
                cancellationToken); 
    }

    public async Task<IReadOnlyCollection<MerchantCredential>> GetByMerchantIdAsync(Guid merchantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.MerchantCredentials
            .AsNoTracking()
            .Where(x => x.MerchantId == merchantId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(MerchantCredential credential, CancellationToken cancellationToken = default)
    {
        await _dbContext.MerchantCredentials.AddAsync(credential, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
    public async Task<ICollection<MerchantCredential?>> GetMerchantCredentialAsync(Guid merchantId,CancellationToken cancellationToken = default)
    {
        var credentials = await  _dbContext.MerchantCredentials
            .Where(x => x.MerchantId == merchantId)
            .ToListAsync(cancellationToken);
        return credentials;
    }

    public async Task<bool> RevokeCredentialAsync(Guid credentialId, Guid merchantId, CancellationToken cancellationToken = default)
    {
        var credential = await GetByIdAsync(credentialId, merchantId, cancellationToken);
        if (credential == null)
        {
            return false; // Credential not found
        }
        credential.Status = CredentialStatus.Revoked;
        credential.RevokedAtUtc = DateTimeOffset.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
