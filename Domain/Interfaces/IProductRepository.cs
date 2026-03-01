namespace Domain.Interfaces;

/// <summary>
/// Specific repository interface for Product entity operations.
/// </summary>
public interface IProductRepository : IRepository<Entities.Product>
{
    /// <summary>
    /// Gets all active products asynchronously.
    /// </summary>
    /// <returns>Collection of active products.</returns>
    Task<IEnumerable<Entities.Product>> GetAllActiveAsync();

    /// <summary>
    /// Checks if a product with the given name exists asynchronously.
    /// </summary>
    /// <param name="name">The product name.</param>
    /// <param name="excludeId">Optional product ID to exclude from check (for updates).</param>
    /// <returns>True if exists, false otherwise.</returns>
    Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null);

    /// <summary>
    /// Gets products by category ID asynchronously.
    /// </summary>
    /// <param name="categoryId">The category ID.</param>
    /// <returns>Collection of products in the category.</returns>
    Task<IEnumerable<Entities.Product>> GetByCategoryIdAsync(Guid categoryId);

    /// <summary>
    /// Searches products by name asynchronously.
    /// </summary>
    /// <param name="searchTerm">The search term.</param>
    /// <returns>Collection of matching products.</returns>
    Task<IEnumerable<Entities.Product>> SearchByNameAsync(string searchTerm);
}
