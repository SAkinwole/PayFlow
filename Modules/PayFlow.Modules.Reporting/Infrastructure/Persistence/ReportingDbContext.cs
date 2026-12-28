using Microsoft.EntityFrameworkCore;

namespace PayFlow.Modules.Reporting.Infrastructure.Persistence;

/// <summary>Persistence boundary owned by the Reporting module. Uses the shared PayFlow SQL database initially.</summary>
public sealed class ReportingDbContext : DbContext
{
    public ReportingDbContext(DbContextOptions<ReportingDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReportingDbContext).Assembly);
    }
}
