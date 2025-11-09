using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

/// <summary>
/// Audit log for tracking changes to user data
/// </summary>
public class AuditLog
{
    /// <summary>
    /// Unique identifier for the audit log entry
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID of the user who performed the action
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// Email of the user who performed the action
    /// </summary>
    [Required]
    [StringLength(100)]
    public string PerformedBy { get; set; } = string.Empty;

    /// <summary>
    /// Type of action performed (Create, Update, Delete, Login, etc.)
    /// </summary>
    [Required]
    [StringLength(50)]
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// Entity type that was affected
    /// </summary>
    [Required]
    [StringLength(50)]
    public string EntityType { get; set; } = string.Empty;

    /// <summary>
    /// ID of the entity that was affected
    /// </summary>
    public int? EntityId { get; set; }

    /// <summary>
    /// Details about the change
    /// </summary>
    [StringLength(1000)]
    public string? Details { get; set; }

    /// <summary>
    /// IP address from which the action was performed
    /// </summary>
    [StringLength(45)]
    public string? IpAddress { get; set; }

    /// <summary>
    /// User agent of the client
    /// </summary>
    [StringLength(500)]
    public string? UserAgent { get; set; }

    /// <summary>
    /// When the action was performed
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Navigation property to the user
    /// </summary>
    public virtual User? User { get; set; }
}
