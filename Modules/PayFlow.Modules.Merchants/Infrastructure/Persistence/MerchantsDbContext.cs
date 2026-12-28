using Microsoft.EntityFrameworkCore;

namespace PayFlow.Modules.Merchants.Infrastructure.Persistence;

/// <summary>Persistence boundary owned by the Merchants module. Uses the shared PayFlow SQL database initially.</summary>
public sealed class MerchantsDbContext : DbContext
{
    public MerchantsDbContext(DbContextOptions<MerchantsDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MerchantsDbContext).Assembly);
    }
}
