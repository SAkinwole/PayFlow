using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PayFlow.Modules.Settlements.Infrastructure.Persistence;

namespace PayFlow.Modules.Settlements.Composition;

public static class SettlementsModule
{
    public static IServiceCollection AddSettlementsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SettlementsDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        return services;
    }
}
