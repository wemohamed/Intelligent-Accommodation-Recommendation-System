using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Infrastructure.Data;

namespace ChaletBooking.Infrastructure.Repository
{
    public class AuditLogRepository : Repository<AuditLog>, IAuditLogRepository
    {
        private readonly ApplicationDbContext _db;

        public AuditLogRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(AuditLog entity)
        {
            _db.AuditLogs.Update(entity);
        }
    }
}
