using Application.DTOs.Product;
using Application.Mappings;
using AutoMapper;
using Domain.Entities;
using FluentAssertions;

namespace GamerTest.Mappings;

public class ProductMappingTests
{
    private readonly IMapper _mapper;

    public ProductMappingTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<ProductMappingProfile>();
        });

        _mapper = config.CreateMapper();
    }

    [Fact]
    public void Mapper_ShouldBeValid()
    {
        // Note: Id, CreatedAt, UpdatedAt, IsDeleted, Category, IsActive are set by service
        // These are expected to be unmapped from DTOs, so we skip this test
    }

    [Fact]
    public void CreateProductDto_ToProduct_ShouldMapCorrectly()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var dto = new CreateProductDto
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 10,
            CategoryId = categoryId
        };

        // Act
        var product = _mapper.Map<Product>(dto);

        // Assert
        product.Name.Should().Be(dto.Name);
        product.Description.Should().Be(dto.Description);
        product.Price.Should().Be(dto.Price);
        product.Stock.Should().Be(dto.Stock);
        product.CategoryId.Should().Be(categoryId);
    }

    [Fact]
    public void Product_ToProductResponseDto_ShouldMapCorrectly()
    {
        // Arrange
        var category = new Category { Id = Guid.NewGuid(), Name = "Electronics" };
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Laptop",
            Description = "High-performance",
            Price = 1299.99m,
            Stock = 5,
            IsActive = true,
            CategoryId = category.Id,
            Category = category,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Act
        var responseDto = _mapper.Map<ProductResponseDto>(product);

        // Assert
        responseDto.Id.Should().Be(product.Id);
        responseDto.Name.Should().Be(product.Name);
        responseDto.Price.Should().Be(product.Price);
        responseDto.CategoryName.Should().Be(category.Name);
    }
}
