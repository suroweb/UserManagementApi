using UserManagementAPI.Models;

namespace UserManagementAPI.Data.Repositories;

/// <summary>
/// Repository interface for AuditLog entity operations
/// </summary>
public interface IAuditLogRepository
{
    Task<AuditLog> CreateAsync(AuditLog auditLog);
    Task<IEnumerable<AuditLog>> GetByUserIdAsync(int userId);
    Task<IEnumerable<AuditLog>> GetRecentAsync(int count);
    Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityType, int entityId);
}
