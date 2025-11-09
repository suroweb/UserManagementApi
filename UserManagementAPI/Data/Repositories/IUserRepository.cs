using UserManagementAPI.Models;

namespace UserManagementAPI.Data.Repositories;

/// <summary>
/// Repository interface for User entity operations
/// </summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm, string? sortBy, bool sortDescending);
    Task<int> GetTotalCountAsync(string? searchTerm);
    Task<User> CreateAsync(User user);
    Task<User> UpdateAsync(User user);
    Task DeleteAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludeUserId = null);
    Task<IEnumerable<User>> GetByDepartmentAsync(string department);
    Task<IEnumerable<User>> GetActiveUsersAsync();
}
