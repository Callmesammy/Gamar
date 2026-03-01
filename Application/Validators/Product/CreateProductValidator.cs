using FluentValidation;

namespace Application.Validators.Product;

/// <summary>
/// Validator for CreateProductDto.
/// Validates product creation requests.
/// </summary>
public class CreateProductValidator : AbstractValidator<DTOs.Product.CreateProductDto>
{
    /// <summary>
    /// Initializes a new instance of the CreateProductValidator class.
    /// </summary>
    public CreateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Product name is required.")
            .MaximumLength(100)
            .WithMessage("Product name cannot exceed 100 characters.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Product price cannot be negative.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Stock quantity cannot be negative.");

        RuleFor(x => x.CategoryId)
            .NotEqual(Guid.Empty)
            .WithMessage("Category ID must be a valid GUID.");
    }
}
