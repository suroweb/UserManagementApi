using UserManagementAPI.Data.Repositories;
using UserManagementAPI.Models;
using UserManagementAPI.Models.DTOs;

namespace UserManagementAPI.Services;

/// <summary>
/// User service implementation for business logic operations
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly ILogger<UserService> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserService(
        IUserRepository userRepository,
        IAuditLogRepository auditLogRepository,
        ILogger<UserService> logger,
        IHttpContextAccessor httpContextAccessor)
    {
        _userRepository = userRepository;
        _auditLogRepository = auditLogRepository;
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<PaginatedResult<UserDto>> GetAllUsersAsync(int pageNumber, int pageSize, string? searchTerm, string? sortBy, bool sortDescending)
    {
        var users = await _userRepository.GetAllAsync(pageNumber, pageSize, searchTerm, sortBy, sortDescending);
        var totalCount = await _userRepository.GetTotalCountAsync(searchTerm);

        var userDtos = users.Select(MapToDto);

        return new PaginatedResult<UserDto>
        {
            Items = userDtos,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        return user != null ? MapToDto(user) : null;
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto createUserDto)
    {
        if (await _userRepository.EmailExistsAsync(createUserDto.Email))
        {
            throw new InvalidOperationException($"User with email {createUserDto.Email} already exists");
        }

        var user = new User
        {
            FirstName = createUserDto.FirstName,
            LastName = createUserDto.LastName,
            Email = createUserDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password),
            Department = createUserDto.Department,
            Role = createUserDto.Role,
            PhoneNumber = createUserDto.PhoneNumber,
            JobTitle = createUserDto.JobTitle,
            IsActive = createUserDto.IsActive,
            CreatedDate = DateTime.UtcNow,
            IsDeleted = false
        };

        var createdUser = await _userRepository.CreateAsync(user);

        await LogAuditAsync(
            GetCurrentUserId(),
            "Create",
            "User",
            createdUser.Id,
            $"Created user: {createdUser.Email}",
            GetClientIp(),
            GetUserAgent()
        );

        _logger.LogInformation("Created user with ID {UserId}", createdUser.Id);

        return MapToDto(createdUser);
    }

    public async Task<UserDto> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {id} not found");
        }

        if (await _userRepository.EmailExistsAsync(updateUserDto.Email, id))
        {
            throw new InvalidOperationException($"User with email {updateUserDto.Email} already exists");
        }

        user.FirstName = updateUserDto.FirstName;
        user.LastName = updateUserDto.LastName;
        user.Email = updateUserDto.Email;
        user.Department = updateUserDto.Department;
        user.Role = updateUserDto.Role;
        user.PhoneNumber = updateUserDto.PhoneNumber;
        user.JobTitle = updateUserDto.JobTitle;
        user.IsActive = updateUserDto.IsActive;

        var updatedUser = await _userRepository.UpdateAsync(user);

        await LogAuditAsync(
            GetCurrentUserId(),
            "Update",
            "User",
            updatedUser.Id,
            $"Updated user: {updatedUser.Email}",
            GetClientIp(),
            GetUserAgent()
        );

        _logger.LogInformation("Updated user with ID {UserId}", updatedUser.Id);

        return MapToDto(updatedUser);
    }

    public async Task<bool> ChangePasswordAsync(int id, ChangePasswordDto changePasswordDto)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
        {
            return false;
        }

        // Verify current password
        if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.CurrentPassword, user.PasswordHash))
        {
            throw new InvalidOperationException("Current password is incorrect");
        }

        // Update password
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);
        await _userRepository.UpdateAsync(user);

        await LogAuditAsync(
            GetCurrentUserId(),
            "PasswordChange",
            "User",
            user.Id,
            $"Password changed for user: {user.Email}",
            GetClientIp(),
            GetUserAgent()
        );

        _logger.LogInformation("Password changed for user with ID {UserId}", user.Id);

        return true;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
        {
            return false;
        }

        await _userRepository.DeleteAsync(id);

        await LogAuditAsync(
            GetCurrentUserId(),
            "Delete",
            "User",
            id,
            $"Deleted user: {user.Email}",
            GetClientIp(),
            GetUserAgent()
        );

        _logger.LogInformation("Deleted user with ID {UserId}", id);

        return true;
    }

    private UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Department = user.Department,
            Role = user.Role,
            CreatedDate = user.CreatedDate,
            UpdatedDate = user.UpdatedDate,
            IsActive = user.IsActive,
            PhoneNumber = user.PhoneNumber,
            JobTitle = user.JobTitle,
            LastLoginDate = user.LastLoginDate
        };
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

    private int? GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        return userIdClaim != null ? int.Parse(userIdClaim.Value) : null;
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
