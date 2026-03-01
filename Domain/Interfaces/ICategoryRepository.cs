namespace Domain.Interfaces;

/// <summary>
/// Specific repository interface for Category entity operations.
/// </summary>
public interface ICategoryRepository : IRepository<Entities.Category>
{
    /// <summary>
    /// Gets all active categories asynchronously.
    /// </summary>
    /// <returns>Collection of active categories.</returns>
    Task<IEnumerable<Entities.Category>> GetAllActiveAsync();

    /// <summary>
    /// Checks if a category with the given name exists asynchronously.
    /// </summary>
    /// <param name="name">The category name.</param>
    /// <param name="excludeId">Optional category ID to exclude from check (for updates).</param>
    /// <returns>True if exists, false otherwise.</returns>
    Task<bool> IsNameUniqueAsync(string name, Guid? excludeId = null);
}
