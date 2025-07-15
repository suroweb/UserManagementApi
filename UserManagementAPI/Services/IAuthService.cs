using System.Threading.Tasks;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public interface IAuthService
    {
        Task<AuthToken> GenerateTokenAsync(string username, string password);
        bool ValidateToken(string token);
    }
}