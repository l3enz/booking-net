using backend.Application.Interfaces;
using backend.Application.Services;
using backend.Domain.Interfaces;
using backend.Infrastructure.Repositories;

namespace backend.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Repositories (Scoped - one per request)
        services.AddScoped<IUserRepository, UserRepository>();

        // Services (Scoped - one per request)
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}
