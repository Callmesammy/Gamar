using Application.DTOs.Product;
using Application.Validators.Product;
using FluentAssertions;

namespace GamerTest.Validators;

public class ProductValidatorTests
{
    private readonly CreateProductValidator _createValidator = new();
    private readonly UpdateProductValidator _updateValidator = new();

    [Fact]
    public void CreateProductValidator_WithValidData_ShouldPass()
    {
        // Arrange
        var dto = new CreateProductDto
        {
            Name = "Laptop",
            Description = "High-performance laptop",
            Price = 1299.99m,
            Stock = 10,
            CategoryId = Guid.NewGuid()
        };

        // Act
        var result = _createValidator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void CreateProductValidator_WithoutName_ShouldFail()
    {
        // Arrange
        var dto = new CreateProductDto
        {
            Name = "",
            Description = "High-performance laptop",
            Price = 1299.99m,
            Stock = 10,
            CategoryId = Guid.NewGuid()
        };

        // Act
        var result = _createValidator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public void CreateProductValidator_WithNegativePrice_ShouldFail()
    {
        // Arrange
        var dto = new CreateProductDto
        {
            Name = "Product",
            Description = "Description",
            Price = -10m,
            Stock = 10,
            CategoryId = Guid.NewGuid()
        };

        // Act
        var result = _createValidator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Price");
    }

    [Fact]
    public void CreateProductValidator_WithNegativeStock_ShouldFail()
    {
        // Arrange
        var dto = new CreateProductDto
        {
            Name = "Product",
            Description = "Description",
            Price = 99.99m,
            Stock = -5,
            CategoryId = Guid.NewGuid()
        };

        // Act
        var result = _createValidator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void UpdateProductValidator_WithPartialData_ShouldPass()
    {
        // Arrange
        var dto = new UpdateProductDto
        {
            Name = "Updated Laptop",
            Price = 1399.99m
        };

        // Act
        var result = _updateValidator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
