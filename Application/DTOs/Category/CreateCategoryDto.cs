namespace Application.DTOs.Category;

/// <summary>
/// DTO for creating a new category.
/// </summary>
public class CreateCategoryDto
{
    /// <summary>
    /// Category name (required, must be unique).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Optional category description.
    /// </summary>
    public string? Description { get; set; }
}
