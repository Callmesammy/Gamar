namespace Application.Common;

/// <summary>
/// Generic API response wrapper for all API endpoints.
/// Provides standardized response structure with data, messages, and status.
/// </summary>
/// <typeparam name="T">The type of data being returned.</typeparam>
public class ApiResponse<T>
{
    /// <summary>
    /// Indicates whether the operation was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// The response data payload.
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Human-readable message describing the response.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// HTTP status code.
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// List of validation or error messages.
    /// </summary>
    public IEnumerable<string>? Errors { get; set; }

    /// <summary>
    /// Timestamp when the response was created.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Creates a successful API response.
    /// </summary>
    /// <param name="data">The response data.</param>
    /// <param name="message">Optional success message.</param>
    /// <param name="statusCode">HTTP status code (default 200 OK).</param>
    /// <returns>An ApiResponse with success = true.</returns>
    public static ApiResponse<T> SuccessResponse(
        T? data,
        string message = "Operation completed successfully.",
        int statusCode = 200)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Data = data,
            Message = message,
            StatusCode = statusCode
        };
    }

    /// <summary>
    /// Creates a failed API response.
    /// </summary>
    /// <param name="message">Error message.</param>
    /// <param name="statusCode">HTTP status code.</param>
    /// <param name="errors">Optional list of error details.</param>
    /// <returns>An ApiResponse with success = false.</returns>
    public static ApiResponse<T> FailureResponse(
        string message,
        int statusCode = 400,
        IEnumerable<string>? errors = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Data = default,
            Message = message,
            StatusCode = statusCode,
            Errors = errors
        };
    }

    /// <summary>
    /// Creates a validation error response.
    /// </summary>
    /// <param name="errors">List of validation errors.</param>
    /// <returns>An ApiResponse with validation errors.</returns>
    public static ApiResponse<T> ValidationErrorResponse(IEnumerable<string> errors)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Data = default,
            Message = "Validation failed.",
            StatusCode = 422,
            Errors = errors
        };
    }
}
