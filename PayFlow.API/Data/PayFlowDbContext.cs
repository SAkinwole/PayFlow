using Microsoft.EntityFrameworkCore;
using PayFlow.Modules.Merchants.Domain.Entities;

namespace PayFlow.API.Data;

public class PayFlowDbContext : DbContext
{
    public PayFlowDbContext(DbContextOptions<PayFlowDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //// Transitional compatibility: the Merchant mappings now live in the Merchants module.
        //modelBuilder.ApplyConfiguration(new MerchantConfiguration());
        //modelBuilder.ApplyConfiguration(new MerchantCredentialConfiguration());
    }

    public DbSet<Merchant> Merchants => Set<Merchant>();
    public DbSet<MerchantCredential> MerchantCredentials => Set<MerchantCredential>();
}
