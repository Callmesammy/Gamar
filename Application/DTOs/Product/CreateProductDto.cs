namespace Application.DTOs.Product;

/// <summary>
/// DTO for creating a new product.
/// </summary>
public class CreateProductDto
{
    /// <summary>
    /// Product name (required, max 100 characters, must be unique).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Optional product description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Product price (required, cannot be negative).
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Product stock quantity (default 0).
    /// </summary>
    public int Stock { get; set; }

    /// <summary>
    /// Category ID for the product (foreign key).
    /// </summary>
    public Guid CategoryId { get; set; }
}
