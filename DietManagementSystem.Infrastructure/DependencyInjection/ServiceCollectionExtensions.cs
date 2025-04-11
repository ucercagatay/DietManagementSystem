using DietManagementSystem.Application.Business.Services.Auth;
using DietManagementSystem.Application.Business.Services.Client;
using DietManagementSystem.Application.Business.Services.DietPlan;
using DietManagementSystem.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DietManagementSystem.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IMealService, MealService>();
        services.AddScoped<IDietPlanService, DietPlanService>();

        return services;
    }
}