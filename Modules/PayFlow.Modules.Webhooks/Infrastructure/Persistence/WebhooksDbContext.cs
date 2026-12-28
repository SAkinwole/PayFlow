using Microsoft.EntityFrameworkCore;

namespace PayFlow.Modules.Webhooks.Infrastructure.Persistence;

/// <summary>Persistence boundary owned by the Webhooks module. Uses the shared PayFlow SQL database initially.</summary>
public sealed class WebhooksDbContext : DbContext
{
    public WebhooksDbContext(DbContextOptions<WebhooksDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WebhooksDbContext).Assembly);
    }
}
