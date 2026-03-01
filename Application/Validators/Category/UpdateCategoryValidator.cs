using FluentValidation;

namespace Application.Validators.Category;

/// <summary>
/// Validator for UpdateCategoryDto.
/// Validates category update requests.
/// </summary>
public class UpdateCategoryValidator : AbstractValidator<DTOs.Category.UpdateCategoryDto>
{
    /// <summary>
    /// Initializes a new instance of the UpdateCategoryValidator class.
    /// </summary>
    public UpdateCategoryValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(100)
            .WithMessage("Category name cannot exceed 100 characters.")
            .When(x => x.Name != null);
    }
}
