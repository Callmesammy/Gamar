using Application.DTOs.Category;
using Application.Validators.Category;
using FluentAssertions;

namespace GamerTest.Validators;

public class CategoryValidatorTests
{
    private readonly CreateCategoryValidator _createValidator = new();
    private readonly UpdateCategoryValidator _updateValidator = new();

    [Fact]
    public void CreateCategoryValidator_WithValidData_ShouldPass()
    {
        // Arrange
        var dto = new CreateCategoryDto
        {
            Name = "Electronics",
            Description = "Electronic devices"
        };

        // Act
        var result = _createValidator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void CreateCategoryValidator_WithoutName_ShouldFail()
    {
        // Arrange
        var dto = new CreateCategoryDto
        {
            Name = "",
            Description = "Electronic devices"
        };

        // Act
        var result = _createValidator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public void CreateCategoryValidator_WithNameTooLong_ShouldFail()
    {
        // Arrange
        var dto = new CreateCategoryDto
        {
            Name = new string('a', 101), // More than max length
            Description = "Description"
        };

        // Act
        var result = _createValidator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void UpdateCategoryValidator_WithPartialData_ShouldPass()
    {
        // Arrange
        var dto = new UpdateCategoryDto
        {
            Name = "Updated Category"
        };

        // Act
        var result = _updateValidator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
