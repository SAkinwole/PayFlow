using Microsoft.EntityFrameworkCore;

namespace PayFlow.Modules.Verification.Infrastructure.Persistence;

/// <summary>Persistence boundary owned by the Verification module. Uses the shared PayFlow SQL database initially.</summary>
public sealed class VerificationDbContext : DbContext
{
    public VerificationDbContext(DbContextOptions<VerificationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VerificationDbContext).Assembly);
    }
}
