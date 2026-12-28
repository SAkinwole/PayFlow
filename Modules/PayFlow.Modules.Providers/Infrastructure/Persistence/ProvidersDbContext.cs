using Microsoft.EntityFrameworkCore;

namespace PayFlow.Modules.Providers.Infrastructure.Persistence;

/// <summary>Persistence boundary owned by the Providers module. Uses the shared PayFlow SQL database initially.</summary>
public sealed class ProvidersDbContext : DbContext
{
    public ProvidersDbContext(DbContextOptions<ProvidersDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProvidersDbContext).Assembly);
    }
}
