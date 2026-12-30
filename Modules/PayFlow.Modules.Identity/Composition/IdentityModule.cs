using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PayFlow.Modules.Identity.Application.Commands;
using PayFlow.Modules.Identity.Application.DTOs;
using PayFlow.Modules.Identity.Application.Interfaces;
using PayFlow.Modules.Identity.Application.Queries;
using PayFlow.Modules.Identity.Contracts;
using PayFlow.Modules.Identity.Infrastructure.Persistence;
using PayFlow.Modules.Identity.Infrastructure.Persistence.Entities;
using PayFlow.Modules.Identity.Infrastructure.Persistence.Repositories;
using PayFlow.Modules.Identity.Infrastructure.Services;
using System.Text;

namespace PayFlow.Modules.Identity.Composition;

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
                                    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not configured.");

        services.AddDbContext<IdentityDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                // User settings
                options.User.RequireUniqueEmail = true;

                // Password policy
                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;

                // Lockout policy
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(15);

                // Email verification
                options.SignIn.RequireConfirmedEmail = true;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<IdentityDbContext>()
            .AddDefaultTokenProviders()
            .AddSignInManager();

        services
            .AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.SectionName))
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.SecretKey)
                            && Encoding.UTF8.GetByteCount(settings.SecretKey) >= 32,
                "JWT secret key must contain at least 32 bytes.")
            .Validate(
                settings => settings.AccessTokenExpirationMinutes > 0,
                "Access token expiration must be greater than zero.")
            .Validate(
                settings => settings.RefreshTokenExpirationDays > 0,
                "Refresh token expiration must be greater than zero.")
            .ValidateOnStart();

        services.AddScoped<ITokenGenerator, TokenGenerator>();
        services.AddScoped<IUserAccountService, UserAccountService>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<LoginCommandHandler>();
        services.AddScoped<GetProfileQueryHandler>();
        services.AddScoped<RefreshTokenCommandHandler>();
        services.AddScoped<LogoutCommandHandler>();
        services.AddScoped<LogoutAllCommandHandler>();

        return services;
    }
}
