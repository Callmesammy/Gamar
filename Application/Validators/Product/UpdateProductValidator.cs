using FluentValidation;

namespace Application.Validators.Product;

/// <summary>
/// Validator for UpdateProductDto.
/// Validates product update requests.
/// </summary>
public class UpdateProductValidator : AbstractValidator<DTOs.Product.UpdateProductDto>
{
    /// <summary>
    /// Initializes a new instance of the UpdateProductValidator class.
    /// </summary>
    public UpdateProductValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(100)
            .WithMessage("Product name cannot exceed 100 characters.")
            .When(x => x.Name != null);

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Product price cannot be negative.")
            .When(x => x.Price.HasValue);

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Stock quantity cannot be negative.")
            .When(x => x.Stock.HasValue);

        RuleFor(x => x.CategoryId)
            .NotEqual(Guid.Empty)
            .WithMessage("Category ID must be a valid GUID.")
            .When(x => x.CategoryId.HasValue);
    }
}
