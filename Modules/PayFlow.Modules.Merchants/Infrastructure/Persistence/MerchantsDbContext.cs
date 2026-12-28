using Microsoft.EntityFrameworkCore;
using PayFlow.Modules.Merchants.Domain.Entities;

namespace PayFlow.Modules.Merchants.Infrastructure.Persistence;

public sealed class MerchantsDbContext : DbContext
{
    public MerchantsDbContext(DbContextOptions<MerchantsDbContext> options) : base(options)
    {
    }

    public DbSet<Merchant> Merchants => Set<Merchant>();

    public DbSet<MerchantUser> MerchantUsers => Set<MerchantUser>();

    public DbSet<MerchantCredential> MerchantCredentials => Set<MerchantCredential>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(MerchantsDbContext).Assembly);
    }
}
