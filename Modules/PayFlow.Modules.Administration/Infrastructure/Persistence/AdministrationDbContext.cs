using Microsoft.EntityFrameworkCore;

namespace PayFlow.Modules.Administration.Infrastructure.Persistence;

/// <summary>Persistence boundary owned by the Administration module. Uses the shared PayFlow SQL database initially.</summary>
public sealed class AdministrationDbContext : DbContext
{
    public AdministrationDbContext(DbContextOptions<AdministrationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AdministrationDbContext).Assembly);
    }
}
