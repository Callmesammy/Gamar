using Application.Common;
using Domain.Exceptions;
using FluentValidation;
using System.Net;

namespace Gamar.Middleware;

/// <summary>
/// Global exception handling middleware.
/// Catches all exceptions and returns standardized API responses.
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the GlobalExceptionMiddleware class.
    /// </summary>
    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Invokes the middleware to process the HTTP request.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "An unhandled exception occurred: {Message}", exception.Message);
            await HandleExceptionAsync(context, exception);
        }
    }

    /// <summary>
    /// Handles the exception and returns an appropriate HTTP response.
    /// </summary>
    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            NotFoundException notFound =>
                new { statusCode = HttpStatusCode.NotFound, response = ApiResponse<object>.FailureResponse(notFound.Message, 404) },

            ConflictException conflict =>
                new { statusCode = HttpStatusCode.Conflict, response = ApiResponse<object>.FailureResponse(conflict.Message, 409) },

            ValidationException validation =>
                new { statusCode = HttpStatusCode.UnprocessableEntity, response = ApiResponse<object>.ValidationErrorResponse(validation.Errors.Select(e => e.ErrorMessage)) },

            ArgumentException argument =>
                new { statusCode = HttpStatusCode.BadRequest, response = ApiResponse<object>.FailureResponse(argument.Message, 400) },

            _ =>
                new { statusCode = HttpStatusCode.InternalServerError, response = ApiResponse<object>.FailureResponse("An internal server error occurred.", 500) }
        };

        context.Response.StatusCode = (int)response.statusCode;
        return context.Response.WriteAsJsonAsync(response.response);
    }
}
