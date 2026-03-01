using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions;

/// <summary>
/// Extension methods for registering Infrastructure layer services.
/// </summary>
public static class InfrastructureServiceExtensions
{
    /// <summary>
    /// Adds Infrastructure layer services to the dependency injection container.
    /// Registers repositories, Entity Framework DbContext, and other infrastructure services.
    /// </summary>
    /// <param name="services">The IServiceCollection to add services to.</param>
    /// <param name="connectionString">The database connection string.</param>
    /// <returns>The IServiceCollection for method chaining.</returns>
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        string connectionString)
    {
        // DbContext will be registered here
        // services.AddDbContext<ApplicationDbContext>(options =>
        //     options.UseSqlServer(connectionString));

        // Repositories will be registered here
        // services.AddScoped<IProductRepository, ProductRepository>();
        // services.AddScoped<ICategoryRepository, CategoryRepository>();

        // Services will be registered here
        // services.AddScoped<IProductService, ProductService>();
        // services.AddScoped<ICategoryService, CategoryService>();

        return services;
    }
}
