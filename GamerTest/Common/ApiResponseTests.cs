using Application.Common;
using FluentAssertions;

namespace GamerTest.Common;

public class ApiResponseTests
{
    [Fact]
    public void SuccessResponse_WithData_ShouldReturnCorrectProperties()
    {
        // Arrange
        var data = new { Name = "Test" };
        var message = "Success message";
        var statusCode = 200;

        // Act
        var response = ApiResponse<object>.SuccessResponse(data, message, statusCode);

        // Assert
        response.Success.Should().BeTrue();
        response.Data.Should().Be(data);
        response.Message.Should().Be(message);
        response.StatusCode.Should().Be(statusCode);
        response.Errors.Should().BeNull();
    }

    [Fact]
    public void FailureResponse_WithMessage_ShouldReturnFalseSuccess()
    {
        // Arrange
        var message = "Error occurred";
        var statusCode = 400;

        // Act
        var response = ApiResponse<object>.FailureResponse(message, statusCode);

        // Assert
        response.Success.Should().BeFalse();
        response.Data.Should().BeNull();
        response.Message.Should().Be(message);
        response.StatusCode.Should().Be(statusCode);
    }

    [Fact]
    public void ValidationErrorResponse_WithErrors_ShouldReturnValidationErrors()
    {
        // Arrange
        var errors = new[] { "Error 1", "Error 2", "Error 3" };

        // Act
        var response = ApiResponse<object>.ValidationErrorResponse(errors);

        // Assert
        response.Success.Should().BeFalse();
        response.Errors.Should().Equal(errors);
        response.StatusCode.Should().Be(422);
    }

    [Fact]
    public void Response_ShouldHaveTimestamp()
    {
        // Arrange
        var beforeTime = DateTime.UtcNow;

        // Act
        var response = ApiResponse<object>.SuccessResponse(null, "Test", 200);
        var afterTime = DateTime.UtcNow;

        // Assert
        response.Timestamp.Should().BeOnOrAfter(beforeTime);
        response.Timestamp.Should().BeOnOrBefore(afterTime);
    }
}
