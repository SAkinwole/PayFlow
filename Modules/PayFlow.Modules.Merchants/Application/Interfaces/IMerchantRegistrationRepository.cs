using PayFlow.Modules.Merchants.Domain.Entities;

namespace PayFlow.Modules.Merchants.Application.Interfaces;

public interface IMerchantRegistrationRepository
{
    Task AddAsync(Merchant merchant, CancellationToken cancellationToken = default);
    Task<bool> ExistsByOfficialEmailAsync(string officialEmail, CancellationToken cancellationToken = default);
}