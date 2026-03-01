using Application.Common;
using Application.DTOs.Product;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gamar.Controllers;

/// <summary>
/// API controller for managing products.
/// Provides endpoints for CRUD operations on products.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    /// <summary>
    /// Initializes a new instance of the ProductsController class.
    /// </summary>
    public ProductsController(IProductService productService, ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    /// <summary>
    /// Gets all products with pagination.
    /// </summary>
    /// <param name="pageNumber">The page number (default 1).</param>
    /// <param name="pageSize">The page size (default 10).</param>
    /// <returns>List of products.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProductResponseDto>>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        _logger.LogInformation("Getting all products - Page: {PageNumber}, PageSize: {PageSize}", pageNumber, pageSize);
        
        var products = await _productService.GetAllProductsAsync(pageNumber, pageSize);
        
        return Ok(ApiResponse<IEnumerable<ProductResponseDto>>.SuccessResponse(
            products,
            "Products retrieved successfully.",
            200));
    }

    /// <summary>
    /// Gets a single product by ID.
    /// </summary>
    /// <param name="id">The product ID.</param>
    /// <returns>The product details.</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductResponseDto>>> GetById(Guid id)
    {
        _logger.LogInformation("Getting product by ID: {ProductId}", id);
        
        var product = await _productService.GetProductByIdAsync(id);
        
        if (product == null)
            return NotFound(ApiResponse<ProductResponseDto>.FailureResponse("Product not found.", 404));

        return Ok(ApiResponse<ProductResponseDto>.SuccessResponse(product, "Product retrieved successfully.", 200));
    }

    /// <summary>
    /// Searches products by name.
    /// </summary>
    /// <param name="searchTerm">The search term.</param>
    /// <returns>List of matching products.</returns>
    [HttpGet("search/{searchTerm}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProductResponseDto>>>> Search(string searchTerm)
    {
        _logger.LogInformation("Searching products with term: {SearchTerm}", searchTerm);
        
        var products = await _productService.SearchProductsAsync(searchTerm);
        
        return Ok(ApiResponse<IEnumerable<ProductResponseDto>>.SuccessResponse(
            products,
            "Search results retrieved successfully.",
            200));
    }

    /// <summary>
    /// Gets products by category.
    /// </summary>
    /// <param name="categoryId">The category ID.</param>
    /// <returns>List of products in the category.</returns>
    [HttpGet("category/{categoryId}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProductResponseDto>>>> GetByCategory(Guid categoryId)
    {
        _logger.LogInformation("Getting products by category: {CategoryId}", categoryId);
        
        var products = await _productService.GetProductsByCategoryAsync(categoryId);
        
        return Ok(ApiResponse<IEnumerable<ProductResponseDto>>.SuccessResponse(
            products,
            "Products in category retrieved successfully.",
            200));
    }

    /// <summary>
    /// Creates a new product.
    /// </summary>
    /// <param name="createProductDto">The product creation data.</param>
    /// <returns>The created product.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<ProductResponseDto>>> Create(CreateProductDto createProductDto)
    {
        _logger.LogInformation("Creating new product: {ProductName}", createProductDto.Name);
        
        var product = await _productService.CreateProductAsync(createProductDto);
        
        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            ApiResponse<ProductResponseDto>.SuccessResponse(product, "Product created successfully.", 201));
    }

    /// <summary>
    /// Updates an existing product.
    /// </summary>
    /// <param name="id">The product ID.</param>
    /// <param name="updateProductDto">The product update data.</param>
    /// <returns>The updated product.</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<ProductResponseDto>>> Update(Guid id, UpdateProductDto updateProductDto)
    {
        _logger.LogInformation("Updating product: {ProductId}", id);
        
        var product = await _productService.UpdateProductAsync(id, updateProductDto);
        
        return Ok(ApiResponse<ProductResponseDto>.SuccessResponse(product, "Product updated successfully.", 200));
    }

    /// <summary>
    /// Deletes a product (soft delete).
    /// </summary>
    /// <param name="id">The product ID.</param>
    /// <returns>Success response.</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        _logger.LogInformation("Deleting product: {ProductId}", id);
        
        await _productService.DeleteProductAsync(id);
        
        return Ok(ApiResponse<object>.SuccessResponse(
            new { id = id },
            "Product deleted successfully.",
            200));
    }
}
