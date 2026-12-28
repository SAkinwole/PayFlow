using Microsoft.EntityFrameworkCore;
using PayFlow.Modules.Merchants.Application.Interfaces;
using PayFlow.Modules.Merchants.Domain.Entities;

namespace PayFlow.Modules.Merchants.Infrastructure.Persistence.Repositories;

internal sealed class MerchantRegistrationRepository : IMerchantRegistrationRepository
{
    private readonly MerchantsDbContext _dbContext;
    public MerchantRegistrationRepository(MerchantsDbContext dbContext)
    {
        _dbContext = dbContext; 
    }

    public async Task AddAsync(Merchant merchant, CancellationToken cancellationToken = default)
    {
        await _dbContext.Merchants.AddAsync(merchant, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> ExistsByOfficialEmailAsync(string officialEmail, CancellationToken cancellationToken = default)
    {
        return _dbContext.Merchants.AnyAsync(
          merchant => merchant.OfficialEmail == officialEmail,
          cancellationToken);
    }
}