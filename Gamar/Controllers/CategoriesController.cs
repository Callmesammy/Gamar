using Application.Common;
using Application.DTOs.Category;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gamar.Controllers;

/// <summary>
/// API controller for managing categories.
/// Provides endpoints for CRUD operations on product categories.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly ILogger<CategoriesController> _logger;

    /// <summary>
    /// Initializes a new instance of the CategoriesController class.
    /// </summary>
    public CategoriesController(ICategoryService categoryService, ILogger<CategoriesController> logger)
    {
        _categoryService = categoryService;
        _logger = logger;
    }

    /// <summary>
    /// Gets all categories.
    /// </summary>
    /// <returns>List of all active categories.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<CategoryResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<CategoryResponseDto>>>> GetAll()
    {
        _logger.LogInformation("Getting all categories");
        
        var categories = await _categoryService.GetAllCategoriesAsync();
        
        return Ok(ApiResponse<IEnumerable<CategoryResponseDto>>.SuccessResponse(
            categories,
            "Categories retrieved successfully.",
            200));
    }

    /// <summary>
    /// Gets a category by ID.
    /// </summary>
    /// <param name="id">The category ID.</param>
    /// <returns>The category details or 404 if not found.</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<CategoryResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CategoryResponseDto>>> GetById([FromRoute] Guid id)
    {
        _logger.LogInformation("Getting category by ID: {CategoryId}", id);
        
        var category = await _categoryService.GetCategoryByIdAsync(id);
        
        if (category == null)
        {
            return NotFound(ApiResponse<object>.FailureResponse("Category not found.", 404));
        }
        
        return Ok(ApiResponse<CategoryResponseDto>.SuccessResponse(
            category,
            "Category retrieved successfully.",
            200));
    }

    /// <summary>
    /// Creates a new category.
    /// </summary>
    /// <param name="createCategoryDto">The category creation data.</param>
    /// <returns>The created category with 201 status, or 400/409 if validation fails.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CategoryResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<CategoryResponseDto>>> Create([FromBody] CreateCategoryDto createCategoryDto)
    {
        _logger.LogInformation("Creating new category: {CategoryName}", createCategoryDto.Name);
        
        var result = await _categoryService.CreateCategoryAsync(createCategoryDto);
        
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<CategoryResponseDto>.SuccessResponse(
            result,
            "Category created successfully.",
            201));
    }

    /// <summary>
    /// Updates an existing category.
    /// </summary>
    /// <param name="id">The category ID to update.</param>
    /// <param name="updateCategoryDto">The category update data.</param>
    /// <returns>The updated category or 404/409 if operation fails.</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<CategoryResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<CategoryResponseDto>>> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateCategoryDto updateCategoryDto)
    {
        _logger.LogInformation("Updating category: {CategoryId}", id);
        
        var result = await _categoryService.UpdateCategoryAsync(id, updateCategoryDto);
        
        return Ok(ApiResponse<CategoryResponseDto>.SuccessResponse(
            result,
            "Category updated successfully.",
            200));
    }

    /// <summary>
    /// Deletes (soft deletes) a category.
    /// </summary>
    /// <param name="id">The category ID to delete.</param>
    /// <returns>Success response or 404 if not found.</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Delete([FromRoute] Guid id)
    {
        _logger.LogInformation("Deleting category: {CategoryId}", id);
        
        await _categoryService.DeleteCategoryAsync(id);
        
        return Ok(ApiResponse<object>.SuccessResponse(
            null,
            "Category deleted successfully.",
            200));
    }
}
