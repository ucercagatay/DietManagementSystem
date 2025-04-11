using DietManagementSystem.Application.Business.Mappings;
using Microsoft.Extensions.DependencyInjection;

namespace DietManagementSystem.Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(UserProfile).Assembly);
        services.AddAutoMapper(typeof(MealProfile).Assembly);
        services.AddAutoMapper(typeof(DietPlanProfile).Assembly);
        return services;
    }
}