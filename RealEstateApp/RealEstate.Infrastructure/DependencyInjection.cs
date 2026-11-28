using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Infrastructure.Persistence;
using RealEstate.Infrastructure.Persistence.Identity;
using RealEstate.Application.Common.Interfaces;
using RealEstate.Infrastructure.Persistence.Security;
using RealEstate.Infrastructure.Persistence.Repositories;
using RealEstate.Infrastructure.Storage;

namespace RealEstate.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers MySQL DbContext and ASP.NET Core Identity for the API project.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

        services.AddDataProtection();

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySQL(connectionString));
        services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<IPropertyRepository, PropertyRepository>();
        services.AddScoped<IBuyerRepository, BuyerRepository>();
        services.AddScoped<IDashboardRepository, DashboardRepository>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        return services;
    }
}
