namespace UserManagementAPI.Models.DTOs;

/// <summary>
/// Data transfer object for user information (without sensitive data)
/// </summary>
public class UserDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public bool IsActive { get; set; }
    public string? PhoneNumber { get; set; }
    public string? JobTitle { get; set; }
    public DateTime? LastLoginDate { get; set; }
}
