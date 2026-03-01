namespace Application.Services.Interfaces;

/// <summary>
/// Service interface for product management operations.
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Creates a new product asynchronously.
    /// </summary>
    /// <param name="createProductDto">The product creation data.</param>
    /// <returns>The created product response.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">Thrown if product name already exists.</exception>
    /// <exception cref="Domain.Exceptions.NotFoundException">Thrown if category is not found.</exception>
    Task<DTOs.Product.ProductResponseDto> CreateProductAsync(DTOs.Product.CreateProductDto createProductDto);

    /// <summary>
    /// Updates an existing product asynchronously.
    /// </summary>
    /// <param name="id">The product ID to update.</param>
    /// <param name="updateProductDto">The product update data.</param>
    /// <returns>The updated product response.</returns>
    /// <exception cref="Domain.Exceptions.NotFoundException">Thrown if product or category is not found.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">Thrown if product name already exists.</exception>
    Task<DTOs.Product.ProductResponseDto> UpdateProductAsync(Guid id, DTOs.Product.UpdateProductDto updateProductDto);

    /// <summary>
    /// Deletes (soft deletes) a product asynchronously.
    /// </summary>
    /// <param name="id">The product ID to delete.</param>
    /// <exception cref="Domain.Exceptions.NotFoundException">Thrown if product is not found.</exception>
    Task DeleteProductAsync(Guid id);

    /// <summary>
    /// Gets all products asynchronously (paginated).
    /// </summary>
    /// <param name="pageNumber">The page number (1-based).</param>
    /// <param name="pageSize">The page size.</param>
    /// <returns>Collection of active products.</returns>
    Task<IEnumerable<DTOs.Product.ProductResponseDto>> GetAllProductsAsync(int pageNumber = 1, int pageSize = 10);

    /// <summary>
    /// Gets a single product by ID asynchronously.
    /// </summary>
    /// <param name="id">The product ID.</param>
    /// <returns>The product response or null if not found.</returns>
    Task<DTOs.Product.ProductResponseDto?> GetProductByIdAsync(Guid id);

    /// <summary>
    /// Searches products by name asynchronously.
    /// </summary>
    /// <param name="searchTerm">The search term.</param>
    /// <returns>Collection of matching active products.</returns>
    Task<IEnumerable<DTOs.Product.ProductResponseDto>> SearchProductsAsync(string searchTerm);

    /// <summary>
    /// Gets products by category ID asynchronously.
    /// </summary>
    /// <param name="categoryId">The category ID.</param>
    /// <returns>Collection of products in the category.</returns>
    Task<IEnumerable<DTOs.Product.ProductResponseDto>> GetProductsByCategoryAsync(Guid categoryId);
}
