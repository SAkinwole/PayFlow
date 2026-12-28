using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PayFlow.Modules.Merchants.Infrastructure.Persistence;

namespace PayFlow.Modules.Merchants.Composition;

public static class MerchantsModule
{
    public static IServiceCollection AddMerchantsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<MerchantsDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        return services;
    }
}
