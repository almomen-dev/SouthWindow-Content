using Microsoft.Extensions.DependencyInjection;
using RealEstate.Application.Common.Interfaces;
using RealEstate.Application.Handlers;

namespace RealEstate.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPropertyService, PropertyHandler>();
        services.AddScoped<IBuyerService, BuyerHandler>();
        services.AddScoped<IDashboardService, DashboardHandler>();
        return services;
    }
}
