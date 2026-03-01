namespace Application.DTOs.Product;

/// <summary>
/// DTO for returning product information to the client.
/// </summary>
public class ProductResponseDto
{
    /// <summary>
    /// Unique identifier for the product.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Product name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Product description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Product price.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Current stock quantity.
    /// </summary>
    public int Stock { get; set; }

    /// <summary>
    /// Indicates if the product is active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Category ID associated with this product.
    /// </summary>
    public Guid CategoryId { get; set; }

    /// <summary>
    /// Category name (if available).
    /// </summary>
    public string? CategoryName { get; set; }

    /// <summary>
    /// Timestamp when the product was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the product was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}
