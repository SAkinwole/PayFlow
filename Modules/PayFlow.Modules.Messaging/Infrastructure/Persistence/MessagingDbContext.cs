using Microsoft.EntityFrameworkCore;

namespace PayFlow.Modules.Messaging.Infrastructure.Persistence;

/// <summary>Persistence boundary owned by the Messaging module. Uses the shared PayFlow SQL database initially.</summary>
public sealed class MessagingDbContext : DbContext
{
    public MessagingDbContext(DbContextOptions<MessagingDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MessagingDbContext).Assembly);
    }
}
