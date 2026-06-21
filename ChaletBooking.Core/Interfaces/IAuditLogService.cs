using ChaletBooking.Core.Entities;

namespace ChaletBooking.Core.Interfaces
{
    public interface IAuditLogService
    {
        void Log(string entityType, int entityId, string action, string? description = null);
        IEnumerable<AuditLog> GetLogs(string entityType, int entityId);
    }
}
