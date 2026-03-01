using Application.Mappings;
using Application.Validators.Category;
using Application.Validators.Product;
using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Extensions;

/// <summary>
/// Extension methods for registering Application layer services.
/// </summary>
public static class ApplicationServiceExtensions
{
    /// <summary>
    /// Adds Application layer services to the dependency injection container.
    /// Registers validators, AutoMapper, and other application-level services.
    /// </summary>
    /// <param name="services">The IServiceCollection to add services to.</param>
    /// <returns>The IServiceCollection for method chaining.</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register AutoMapper
        services.AddAutoMapper(typeof(ProductMappingProfile), typeof(CategoryMappingProfile));

        // Register FluentValidation validators
        services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

        return services;
    }
}
