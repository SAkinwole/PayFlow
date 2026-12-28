using Microsoft.EntityFrameworkCore;

namespace PayFlow.Modules.Settlements.Infrastructure.Persistence;

/// <summary>Persistence boundary owned by the Settlements module. Uses the shared PayFlow SQL database initially.</summary>
public sealed class SettlementsDbContext : DbContext
{
    public SettlementsDbContext(DbContextOptions<SettlementsDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SettlementsDbContext).Assembly);
    }
}
