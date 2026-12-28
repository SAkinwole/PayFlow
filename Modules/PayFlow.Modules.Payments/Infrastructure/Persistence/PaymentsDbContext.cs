using Microsoft.EntityFrameworkCore;

namespace PayFlow.Modules.Payments.Infrastructure.Persistence;

/// <summary>Persistence boundary owned by the Payments module. Uses the shared PayFlow SQL database initially.</summary>
public sealed class PaymentsDbContext : DbContext
{
    public PaymentsDbContext(DbContextOptions<PaymentsDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PaymentsDbContext).Assembly);
    }
}
