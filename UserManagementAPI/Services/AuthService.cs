using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public class AuthService : IAuthService
    {
        private static readonly ConcurrentDictionary<string, AuthToken> _tokens = new ConcurrentDictionary<string, AuthToken>();

        public Task<AuthToken> GenerateTokenAsync(string username, string password)
        {
            // Simple demo authentication - accepts any username/password
            // In production, this would validate against a user store
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return Task.FromResult<AuthToken>(null);
            }

            var token = new AuthToken
            {
                Token = $"demo-token-{Guid.NewGuid()}",
                ExpiresAt = DateTime.UtcNow.AddHours(24),
                Username = username
            };

            _tokens[token.Token] = token;
            return Task.FromResult(token);
        }

        public bool ValidateToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return false;
            }

            if (_tokens.TryGetValue(token, out var authToken))
            {
                if (authToken.ExpiresAt > DateTime.UtcNow)
                {
                    return true;
                }
                else
                {
                    // Remove expired token
                    _tokens.TryRemove(token, out _);
                }
            }

            return false;
        }
    }
}