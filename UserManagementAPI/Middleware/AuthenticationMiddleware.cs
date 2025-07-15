using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using UserManagementAPI.Services;

namespace UserManagementAPI.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthenticationMiddleware> _logger;

        public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IAuthService authService)
        {
            // Skip authentication for auth endpoints and swagger
            var path = context.Request.Path.Value?.ToLower() ?? "";
            if (path.Contains("/api/auth/") || path.Contains("/swagger") || path == "/" || path.Contains("/index.html"))
            {
                await _next(context);
                return;
            }

            var token = ExtractToken(context.Request);
            
            if (string.IsNullOrEmpty(token))
            {
                _logger.LogWarning("No authentication token provided");
                await WriteUnauthorizedResponse(context, "No authentication token provided");
                return;
            }

            if (!authService.ValidateToken(token))
            {
                _logger.LogWarning("Invalid or expired token: {Token}", token);
                await WriteUnauthorizedResponse(context, "Invalid or expired token");
                return;
            }

            await _next(context);
        }

        private string ExtractToken(HttpRequest request)
        {
            // Check Authorization header first
            var authHeader = request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrEmpty(authHeader))
            {
                if (authHeader.StartsWith("Bearer ", System.StringComparison.OrdinalIgnoreCase))
                {
                    return authHeader.Substring(7);
                }
                return authHeader;
            }

            // Check X-Auth-Token header as fallback
            return request.Headers["X-Auth-Token"].FirstOrDefault();
        }

        private async Task WriteUnauthorizedResponse(HttpContext context, string message)
        {
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync($"{{\"error\": \"{message}\", \"statusCode\": 401}}");
        }
    }
}