using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers
{
    /// <summary>
    /// Controller for authentication
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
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
        /// Generates a demo authentication token
        /// </summary>
        /// <param name="request">Token request containing username and password</param>
        /// <returns>Authentication token</returns>
        [AllowAnonymous]
        [HttpPost("token")]
        [ProducesResponseType(typeof(AuthToken), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<AuthToken>> GenerateToken([FromBody] TokenRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { error = "Username and password are required", statusCode = 400 });
            }

            var token = await _authService.GenerateTokenAsync(request.Username, request.Password);
            
            if (token == null)
            {
                return Unauthorized(new { error = "Invalid credentials", statusCode = 401 });
            }

            _logger.LogInformation("Token generated for user: {Username}", request.Username);
            return Ok(token);
        }
    }
}