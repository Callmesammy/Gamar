namespace Domain.Entities;

/// <summary>
/// Category entity for organizing products.
/// </summary>
public class Category : BaseEntity
{
    /// <summary>
    /// The name of the category.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Optional description of the category.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indicates if the category is active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Navigation property for products in this category.
    /// </summary>
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
