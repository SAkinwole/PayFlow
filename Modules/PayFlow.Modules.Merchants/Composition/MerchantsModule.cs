using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PayFlow.Modules.Merchants.Application.Commands;
using PayFlow.Modules.Merchants.Application.Interfaces;
using PayFlow.Modules.Merchants.Application.Queries;
using PayFlow.Modules.Merchants.Application.Validators;
using PayFlow.Modules.Merchants.Infrastructure.Persistence;
using PayFlow.Modules.Merchants.Infrastructure.Persistence.Repositories;
using PayFlow.Modules.Merchants.Infrastructure.Services;

namespace PayFlow.Modules.Merchants.Composition;

public static class MerchantsModule
{
    public static IServiceCollection AddMerchantsModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
                                        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not configured.");

        services.AddDbContext<MerchantsDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<IMerchantCredentialRepository, MerchantCredentialRepository>();
        services.AddScoped<IMerchantRegistrationRepository,MerchantRegistrationRepository>();
        services.AddSingleton<IApiCredentialGenerator, ApiCredentialGenerator>();
        services.AddScoped<RevokeMerchantCredentialHandler>();
        services.AddScoped<RotateMerchantCredentialHandler>();
        services.AddScoped<GetMerchantCredentialsHandler>();
        services.AddScoped<RegisterMerchantHandler>();
        services.AddSingleton<RegisterMerchantValidator>();
        services.AddDataProtection();

        return services;
    }
}
