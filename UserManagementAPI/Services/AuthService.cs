using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UserManagementAPI.Data.Repositories;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

/// <summary>
/// JWT-based authentication service implementation
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<AuthService> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;

    // Store refresh tokens in memory (in production, use Redis or database)
    private static readonly ConcurrentDictionary<string, (int UserId, DateTime ExpiresAt)> _refreshTokens = new();

    public AuthService(
        IUserRepository userRepository,
        IAuditLogRepository auditLogRepository,
        IOptions<JwtSettings> jwtSettings,
        ILogger<AuthService> logger,
        IHttpContextAccessor httpContextAccessor)
    {
        _userRepository = userRepository;
        _auditLogRepository = auditLogRepository;
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<AuthToken?> AuthenticateAsync(string email, string password)
    {
        try
        {
            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null || !user.IsActive)
            {
                _logger.LogWarning("Authentication failed for email: {Email}", email);
                return null;
            }

            // Verify password using BCrypt
            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                _logger.LogWarning("Invalid password for email: {Email}", email);
                return null;
            }

            // Update last login date
            user.LastLoginDate = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);

            // Generate JWT token
            var token = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            // Store refresh token
            var refreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
            _refreshTokens[refreshToken] = (user.Id, refreshTokenExpiry);

            // Log authentication
            await LogAuditAsync(user.Id, "Login", "User", user.Id, $"User logged in successfully", GetClientIp(), GetUserAgent());

            _logger.LogInformation("User {UserId} authenticated successfully", user.Id);

            return new AuthToken
            {
                Token = token,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                Username = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                Role = user.Role
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during authentication for email: {Email}", email);
            return null;
        }
    }

    public async Task<AuthToken?> RefreshTokenAsync(string refreshToken)
    {
        try
        {
            if (!_refreshTokens.TryGetValue(refreshToken, out var tokenData))
            {
                _logger.LogWarning("Invalid refresh token");
                return null;
            }

            if (tokenData.ExpiresAt < DateTime.UtcNow)
            {
                _refreshTokens.TryRemove(refreshToken, out _);
                _logger.LogWarning("Expired refresh token");
                return null;
            }

            var user = await _userRepository.GetByIdAsync(tokenData.UserId);
            if (user == null || !user.IsActive)
            {
                _refreshTokens.TryRemove(refreshToken, out _);
                return null;
            }

            // Generate new tokens
            var newToken = GenerateJwtToken(user);
            var newRefreshToken = GenerateRefreshToken();

            // Remove old refresh token and store new one
            _refreshTokens.TryRemove(refreshToken, out _);
            var newRefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
            _refreshTokens[newRefreshToken] = (user.Id, newRefreshTokenExpiry);

            _logger.LogInformation("Token refreshed for user {UserId}", user.Id);

            return new AuthToken
            {
                Token = newToken,
                RefreshToken = newRefreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                Username = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                Role = user.Role
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            return null;
        }
    }

    public Task<bool> ValidateTokenAsync(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtSettings.Secret);

            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _jwtSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = _jwtSettings.Audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return Task.FromResult(true);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }

    public Task RevokeTokenAsync(string refreshToken)
    {
        _refreshTokens.TryRemove(refreshToken, out _);
        _logger.LogInformation("Refresh token revoked");
        return Task.CompletedTask;
    }

    private string GenerateJwtToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_jwtSettings.Secret);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("Department", user.Department)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    private async Task LogAuditAsync(int? userId, string action, string entityType, int? entityId, string? details, string? ipAddress, string? userAgent)
    {
        try
        {
            var auditLog = new AuditLog
            {
                UserId = userId,
                PerformedBy = userId.HasValue ? (await _userRepository.GetByIdAsync(userId.Value))?.Email ?? "Unknown" : "System",
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                Details = details,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                Timestamp = DateTime.UtcNow
            };

            await _auditLogRepository.CreateAsync(auditLog);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error logging audit entry");
        }
    }

    private string? GetClientIp()
    {
        return _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
    }

    private string? GetUserAgent()
    {
        return _httpContextAccessor.HttpContext?.Request?.Headers["User-Agent"].ToString();
    }
}
