using Domain.Entities;
using FluentAssertions;

namespace GamerTest.Entities;

public class EntityTests
{
    [Fact]
    public void Product_OnCreation_ShouldHaveDefaults()
    {
        // Arrange & Act
        var product = new Product();

        // Assert
        product.Id.Should().NotBeEmpty();
        product.IsDeleted.Should().BeFalse();
        product.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Category_OnCreation_ShouldHaveDefaults()
    {
        // Arrange & Act
        var category = new Category();

        // Assert
        category.Id.Should().NotBeEmpty();
        category.IsDeleted.Should().BeFalse();
        category.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Product_WithCategory_ShouldMaintainRelationship()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var category = new Category { Id = categoryId, Name = "Electronics" };

        // Act
        var product = new Product
        {
            Name = "Laptop",
            CategoryId = categoryId,
            Category = category
        };

        // Assert
        product.CategoryId.Should().Be(categoryId);
        product.Category.Should().NotBeNull();
        product.Category.Name.Should().Be("Electronics");
    }

    [Fact]
    public void Product_Price_ShouldAcceptDecimal()
    {
        // Arrange & Act
        var product = new Product { Price = 1299.99m };

        // Assert
        product.Price.Should().Be(1299.99m);
    }

    [Fact]
    public void Product_Stock_ShouldBeInteger()
    {
        // Arrange & Act
        var product = new Product { Stock = 100 };

        // Assert
        product.Stock.Should().Be(100);
    }
}
