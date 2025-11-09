using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

/// <summary>
/// Controller for JWT authentication operations
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Authenticates a user and returns a JWT token
    /// </summary>
    /// <param name="request">Login credentials containing email and password</param>
    /// <returns>JWT access token and refresh token</returns>
    /// <response code="200">Returns the JWT token and refresh token</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="401">If the credentials are invalid</response>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthToken), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthToken>> Login([FromBody] TokenRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { error = "Invalid request", statusCode = 400, errors = ModelState });
        }

        var token = await _authService.AuthenticateAsync(request.Email, request.Password);

        if (token == null)
        {
            _logger.LogWarning("Failed login attempt for email: {Email}", request.Email);
            return Unauthorized(new { error = "Invalid email or password", statusCode = 401 });
        }

        _logger.LogInformation("User logged in successfully: {Email}", request.Email);
        return Ok(token);
    }

    /// <summary>
    /// Refreshes an expired JWT token using a refresh token
    /// </summary>
    /// <param name="request">Refresh token request</param>
    /// <returns>New JWT access token and refresh token</returns>
    /// <response code="200">Returns new tokens</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="401">If the refresh token is invalid or expired</response>
    [AllowAnonymous]
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthToken), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthToken>> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { error = "Invalid request", statusCode = 400, errors = ModelState });
        }

        var token = await _authService.RefreshTokenAsync(request.RefreshToken);

        if (token == null)
        {
            _logger.LogWarning("Failed token refresh attempt");
            return Unauthorized(new { error = "Invalid or expired refresh token", statusCode = 401 });
        }

        _logger.LogInformation("Token refreshed successfully");
        return Ok(token);
    }

    /// <summary>
    /// Revokes a refresh token (logout)
    /// </summary>
    /// <param name="request">Refresh token to revoke</param>
    /// <returns>Success message</returns>
    /// <response code="200">Token revoked successfully</response>
    /// <response code="400">If the request is invalid</response>
    [Authorize]
    [HttpPost("revoke")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> RevokeToken([FromBody] RefreshTokenRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { error = "Invalid request", statusCode = 400, errors = ModelState });
        }

        await _authService.RevokeTokenAsync(request.RefreshToken);

        _logger.LogInformation("Token revoked successfully");
        return Ok(new { message = "Token revoked successfully" });
    }

    /// <summary>
    /// Validates if the current JWT token is still valid
    /// </summary>
    /// <returns>Validation result</returns>
    /// <response code="200">Token is valid</response>
    /// <response code="401">Token is invalid or expired</response>
    [Authorize]
    [HttpGet("validate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult ValidateToken()
    {
        // If we reach here, the token is valid (verified by [Authorize] attribute)
        return Ok(new { message = "Token is valid", isValid = true });
    }
}