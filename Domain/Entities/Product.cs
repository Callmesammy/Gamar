namespace Domain.Entities;

/// <summary>
/// Product entity for managing products in the system.
/// </summary>
public class Product : BaseEntity
{
    /// <summary>
    /// The name of the product (required, unique, max 100 characters).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Optional description of the product.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The price of the product (required, non-negative).
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// The stock quantity of the product (default 0).
    /// </summary>
    public int Stock { get; set; }

    /// <summary>
    /// Indicates if the product is active (default true).
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Foreign key to the Category entity.
    /// </summary>
    public Guid CategoryId { get; set; }

    /// <summary>
    /// Navigation property to the associated category.
    /// </summary>
    public Category? Category { get; set; }
}
