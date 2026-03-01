using FluentValidation;

namespace Application.Validators.Category;

/// <summary>
/// Validator for CreateCategoryDto.
/// Validates category creation requests.
/// </summary>
public class CreateCategoryValidator : AbstractValidator<DTOs.Category.CreateCategoryDto>
{
    /// <summary>
    /// Initializes a new instance of the CreateCategoryValidator class.
    /// </summary>
    public CreateCategoryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Category name is required.")
            .MaximumLength(100)
            .WithMessage("Category name cannot exceed 100 characters.");
    }
}
