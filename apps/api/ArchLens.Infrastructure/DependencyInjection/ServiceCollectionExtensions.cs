using ArchLens.Application.Systems;
using ArchLens.Infrastructure.Systems;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ArchLens.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    // Step 2: no config needed yet
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        => services.AddInfrastructure(configuration: null);

    // Step 2/3: config-aware (EF Core later)
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration? configuration)
    {
        // Register repositories
        services.AddSingleton<ISystemRepository, InMemorySystemRepository>();

        // Later (Step 3): use configuration for DbContext, connection strings, etc.
        // if (configuration is not null) { ... }

        return services;
    }
}
