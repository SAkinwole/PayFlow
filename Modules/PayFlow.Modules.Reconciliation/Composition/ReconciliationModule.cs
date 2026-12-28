using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PayFlow.Modules.Reconciliation.Infrastructure.Persistence;

namespace PayFlow.Modules.Reconciliation.Composition;

public static class ReconciliationModule
{
    public static IServiceCollection AddReconciliationModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ReconciliationDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        return services;
    }
}
