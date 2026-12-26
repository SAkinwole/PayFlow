using Microsoft.EntityFrameworkCore;
using PayFlow.API.Modules.Merchants.Domain.Entities;

namespace PayFlow.API.Data;

public class PayFlowDbContext : DbContext
{
    public PayFlowDbContext(DbContextOptions<PayFlowDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(PayFlowDbContext).Assembly);
    }

    public DbSet<Merchant> Merchants => Set<Merchant>();
    public DbSet<MerchantCredential> MerchantCredentials => Set<MerchantCredential>();
}
