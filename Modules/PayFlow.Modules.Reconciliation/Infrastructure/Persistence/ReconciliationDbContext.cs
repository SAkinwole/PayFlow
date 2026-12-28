using Microsoft.EntityFrameworkCore;

namespace PayFlow.Modules.Reconciliation.Infrastructure.Persistence;

/// <summary>Persistence boundary owned by the Reconciliation module. Uses the shared PayFlow SQL database initially.</summary>
public sealed class ReconciliationDbContext : DbContext
{
    public ReconciliationDbContext(DbContextOptions<ReconciliationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReconciliationDbContext).Assembly);
    }
}
