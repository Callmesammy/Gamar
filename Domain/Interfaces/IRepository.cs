namespace Domain.Interfaces;

/// <summary>
/// Generic repository interface for data access operations.
/// </summary>
/// <typeparam name="T">The entity type.</typeparam>
public interface IRepository<T> where T : Entities.BaseEntity
{
    /// <summary>
    /// Gets all entities asynchronously.
    /// </summary>
    /// <returns>Collection of entities.</returns>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Gets an entity by its ID asynchronously.
    /// </summary>
    /// <param name="id">The entity ID.</param>
    /// <returns>The entity or null if not found.</returns>
    Task<T?> GetByIdAsync(Guid id);

    /// <summary>
    /// Adds a new entity asynchronously.
    /// </summary>
    /// <param name="entity">The entity to add.</param>
    /// <returns>The added entity.</returns>
    Task<T> AddAsync(T entity);

    /// <summary>
    /// Updates an existing entity asynchronously.
    /// </summary>
    /// <param name="entity">The entity to update.</param>
    /// <returns>The updated entity.</returns>
    Task<T> UpdateAsync(T entity);

    /// <summary>
    /// Deletes an entity asynchronously (soft delete).
    /// </summary>
    /// <param name="id">The ID of the entity to delete.</param>
    Task DeleteAsync(Guid id);

    /// <summary>
    /// Checks if an entity exists by ID asynchronously.
    /// </summary>
    /// <param name="id">The entity ID.</param>
    /// <returns>True if exists, false otherwise.</returns>
    Task<bool> ExistsAsync(Guid id);

    /// <summary>
    /// Saves changes asynchronously.
    /// </summary>
    Task SaveChangesAsync();
}
