using UserManagementAPI.Models.DTOs;

namespace UserManagementAPI.Services;

/// <summary>
/// User service interface for business logic operations
/// </summary>
public interface IUserService
{
    Task<PaginatedResult<UserDto>> GetAllUsersAsync(int pageNumber, int pageSize, string? searchTerm, string? sortBy, bool sortDescending);
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<UserDto> CreateUserAsync(CreateUserDto createUserDto);
    Task<UserDto> UpdateUserAsync(int id, UpdateUserDto updateUserDto);
    Task<bool> ChangePasswordAsync(int id, ChangePasswordDto changePasswordDto);
    Task<bool> DeleteUserAsync(int id);
}
