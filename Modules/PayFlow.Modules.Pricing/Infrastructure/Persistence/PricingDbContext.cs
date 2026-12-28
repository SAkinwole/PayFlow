using Microsoft.EntityFrameworkCore;

namespace PayFlow.Modules.Pricing.Infrastructure.Persistence;

/// <summary>Persistence boundary owned by the Pricing module. Uses the shared PayFlow SQL database initially.</summary>
public sealed class PricingDbContext : DbContext
{
    public PricingDbContext(DbContextOptions<PricingDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PricingDbContext).Assembly);
    }
}
