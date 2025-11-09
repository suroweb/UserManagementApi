using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

/// <summary>
/// Authentication service interface
/// </summary>
public interface IAuthService
{
    Task<AuthToken?> AuthenticateAsync(string email, string password);
    Task<AuthToken?> RefreshTokenAsync(string refreshToken);
    Task<bool> ValidateTokenAsync(string token);
    Task RevokeTokenAsync(string refreshToken);
}