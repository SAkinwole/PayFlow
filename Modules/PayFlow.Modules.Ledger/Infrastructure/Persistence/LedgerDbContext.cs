using Microsoft.EntityFrameworkCore;

namespace PayFlow.Modules.Ledger.Infrastructure.Persistence;

/// <summary>Persistence boundary owned by the Ledger module. Uses the shared PayFlow SQL database initially.</summary>
public sealed class LedgerDbContext : DbContext
{
    public LedgerDbContext(DbContextOptions<LedgerDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LedgerDbContext).Assembly);
    }
}
