namespace Application.DTOs.Product;

/// <summary>
/// DTO for updating an existing product.
/// All properties are optional to allow partial updates.
/// </summary>
public class UpdateProductDto
{
    /// <summary>
    /// Product name (optional, max 100 characters, must be unique).
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Optional product description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Product price (optional, cannot be negative if provided).
    /// </summary>
    public decimal? Price { get; set; }

    /// <summary>
    /// Product stock quantity (optional).
    /// </summary>
    public int? Stock { get; set; }

    /// <summary>
    /// Indicates if the product is active (optional).
    /// </summary>
    public bool? IsActive { get; set; }

    /// <summary>
    /// Category ID for the product (optional).
    /// </summary>
    public Guid? CategoryId { get; set; }
}
