namespace Application.Services.Interfaces;

/// <summary>
/// Service interface for category management operations.
/// </summary>
public interface ICategoryService
{
    /// <summary>
    /// Creates a new category asynchronously.
    /// </summary>
    /// <param name="createCategoryDto">The category creation data.</param>
    /// <returns>The created category response.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">Thrown if category name already exists.</exception>
    Task<DTOs.Category.CategoryResponseDto> CreateCategoryAsync(DTOs.Category.CreateCategoryDto createCategoryDto);

    /// <summary>
    /// Updates an existing category asynchronously.
    /// </summary>
    /// <param name="id">The category ID to update.</param>
    /// <param name="updateCategoryDto">The category update data.</param>
    /// <returns>The updated category response.</returns>
    /// <exception cref="Domain.Exceptions.NotFoundException">Thrown if category is not found.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">Thrown if category name already exists.</exception>
    Task<DTOs.Category.CategoryResponseDto> UpdateCategoryAsync(Guid id, DTOs.Category.UpdateCategoryDto updateCategoryDto);

    /// <summary>
    /// Deletes (soft deletes) a category asynchronously.
    /// </summary>
    /// <param name="id">The category ID to delete.</param>
    /// <exception cref="Domain.Exceptions.NotFoundException">Thrown if category is not found.</exception>
    Task DeleteCategoryAsync(Guid id);

    /// <summary>
    /// Gets all categories asynchronously.
    /// </summary>
    /// <returns>Collection of active categories.</returns>
    Task<IEnumerable<DTOs.Category.CategoryResponseDto>> GetAllCategoriesAsync();

    /// <summary>
    /// Gets a single category by ID asynchronously.
    /// </summary>
    /// <param name="id">The category ID.</param>
    /// <returns>The category response or null if not found.</returns>
    Task<DTOs.Category.CategoryResponseDto?> GetCategoryByIdAsync(Guid id);
}
