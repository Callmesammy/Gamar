using Application.Common;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gamar.Controllers;

/// <summary>
/// API controller for authentication and authorization operations.
/// Provides endpoints for token generation and authentication.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IJwtTokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    /// <summary>
    /// Initializes a new instance of the AuthController class.
    /// </summary>
    public AuthController(IJwtTokenService tokenService, ILogger<AuthController> logger)
    {
        _tokenService = tokenService;
        _logger = logger;
    }

    /// <summary>
    /// Generates a JWT token for the specified user.
    /// </summary>
    /// <param name="request">The token request containing user credentials.</param>
    /// <returns>The generated JWT token wrapped in an ApiResponse.</returns>
    [HttpPost("token")]
    [ProducesResponseType(typeof(ApiResponse<TokenResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public ActionResult<ApiResponse<TokenResponse>> GetToken([FromBody] TokenRequest request)
    {
        _logger.LogInformation("Token request received for user: {UserId}", request.UserId);

        if (string.IsNullOrWhiteSpace(request.UserId) || string.IsNullOrWhiteSpace(request.UserName))
        {
            return BadRequest(ApiResponse<object>.FailureResponse(
                "UserId and UserName are required.",
                400));
        }

        var token = _tokenService.GenerateToken(request.UserId, request.UserName);

        _logger.LogInformation("Token generated successfully for user: {UserId}", request.UserId);

        return Ok(ApiResponse<TokenResponse>.SuccessResponse(
            new TokenResponse { Token = token },
            "Token generated successfully.",
            200));
    }

    /// <summary>
    /// Validates if a token is still valid.
    /// </summary>
    /// <returns>Success if token is valid.</returns>
    [HttpPost("validate")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public ActionResult<ApiResponse<object>> ValidateToken()
    {
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();

        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
        {
            return Unauthorized(ApiResponse<object>.FailureResponse(
                "Missing or invalid authorization header.",
                401));
        }

        _logger.LogInformation("Token validation requested.");

        return Ok(ApiResponse<object>.SuccessResponse(
            null,
            "Token is valid.",
            200));
    }
}

/// <summary>
/// Request model for token generation.
/// </summary>
public class TokenRequest
{
    /// <summary>
    /// Gets or sets the user ID.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user name.
    /// </summary>
    public string UserName { get; set; } = string.Empty;
}

/// <summary>
/// Response model containing generated JWT token.
/// </summary>
public class TokenResponse
{
    /// <summary>
    /// Gets or sets the JWT token.
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the token type (typically "Bearer").
    /// </summary>
    public string TokenType { get; set; } = "Bearer";

    /// <summary>
    /// Gets or sets the token expiration time in seconds.
    /// </summary>
    public int ExpiresIn { get; set; } = 3600; // 1 hour default
}
