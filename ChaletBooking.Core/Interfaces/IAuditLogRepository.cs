using ChaletBooking.Core.Entities;

namespace ChaletBooking.Core.Interfaces
{
    public interface IAuditLogRepository : IRepository<AuditLog>
    {
        void Update(AuditLog entity);
    }
}
