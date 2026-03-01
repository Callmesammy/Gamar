namespace Application.DTOs.Category;

/// <summary>
/// DTO for updating an existing category.
/// All properties are optional to allow partial updates.
/// </summary>
public class UpdateCategoryDto
{
    /// <summary>
    /// Category name (optional, must be unique if provided).
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Optional category description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indicates if the category is active (optional).
    /// </summary>
    public bool? IsActive { get; set; }
}
