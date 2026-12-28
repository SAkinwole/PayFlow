using Microsoft.EntityFrameworkCore;

namespace PayFlow.Modules.Routing.Infrastructure.Persistence;

/// <summary>Persistence boundary owned by the Routing module. Uses the shared PayFlow SQL database initially.</summary>
public sealed class RoutingDbContext : DbContext
{
    public RoutingDbContext(DbContextOptions<RoutingDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RoutingDbContext).Assembly);
    }
}
