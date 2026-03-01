using Application.Common;
using FluentAssertions;

namespace GamerTest.Integration;

public class QueryFilterTests
{
    [Fact]
    public void QueryFilter_WithValidParameters_ShouldValidate()
    {
        // Arrange
        var filter = new QueryFilter
        {
            PageNumber = 1,
            PageSize = 10,
            SearchTerm = "test"
        };

        // Act
        var errors = filter.Validate();

        // Assert
        errors.Should().BeEmpty();
    }

    [Fact]
    public void QueryFilter_WithInvalidPageNumber_ShouldFail()
    {
        // Arrange
        var filter = new QueryFilter { PageNumber = 0, PageSize = 10 };

        // Act
        var errors = filter.Validate();

        // Assert
        errors.Should().NotBeEmpty();
        errors.Should().Contain(e => e.Contains("PageNumber"));
    }

    [Fact]
    public void QueryFilter_WithPageSizeTooLarge_ShouldFail()
    {
        // Arrange
        var filter = new QueryFilter { PageNumber = 1, PageSize = 101 };

        // Act
        var errors = filter.Validate();

        // Assert
        errors.Should().NotBeEmpty();
        errors.Should().Contain(e => e.Contains("PageSize"));
    }

    [Fact]
    public void QueryFilter_WithNegativePrice_ShouldFail()
    {
        // Arrange
        var filter = new QueryFilter { MinPrice = -10 };

        // Act
        var errors = filter.Validate();

        // Assert
        errors.Should().NotBeEmpty();
        errors.Should().Contain(e => e.Contains("MinPrice"));
    }

    [Fact]
    public void QueryFilter_WithMinPriceGreaterThanMaxPrice_ShouldFail()
    {
        // Arrange
        var filter = new QueryFilter { MinPrice = 100, MaxPrice = 50 };

        // Act
        var errors = filter.Validate();

        // Assert
        errors.Should().NotBeEmpty();
        errors.Should().Contain(e => e.Contains("MinPrice"));
    }

    [Fact]
    public void PagedResult_ShouldCalculatePagesCorrectly()
    {
        // Arrange
        var result = new PagedResult<string>
        {
            Items = new[] { "item1", "item2", "item3" },
            PageNumber = 1,
            PageSize = 10,
            TotalCount = 25
        };

        // Act & Assert
        result.TotalPages.Should().Be(3);
        result.HasNextPage.Should().BeTrue();
        result.HasPreviousPage.Should().BeFalse();
    }

    [Fact]
    public void PagedResult_OnLastPage_ShouldNotHaveNextPage()
    {
        // Arrange
        var result = new PagedResult<string>
        {
            Items = new[] { "item1" },
            PageNumber = 3,
            PageSize = 10,
            TotalCount = 25
        };

        // Act & Assert
        result.HasNextPage.Should().BeFalse();
        result.HasPreviousPage.Should().BeTrue();
    }
}
