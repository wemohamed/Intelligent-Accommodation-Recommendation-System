using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using Microsoft.AspNetCore.Http;

namespace ChaletBooking.Web.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditLogService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public void Log(string entityType, int entityId, string action, string? description = null)
        {
            var user = _httpContextAccessor.HttpContext?.User?.Identity?.Name?.Split('@')[0];

            var auditLog = new AuditLog
            {
                EntityType = entityType,
                EntityId = entityId,
                Action = action,
                Description = description,
                PerformedBy = user,
                PerformedAt = DateTime.UtcNow
            };

            _unitOfWork.AuditLog.Add(auditLog);
            _unitOfWork.Save();
        }

        public IEnumerable<AuditLog> GetLogs(string entityType, int entityId)
        {
            return _unitOfWork.AuditLog
                .GetAll(l => l.EntityType == entityType && l.EntityId == entityId)
                .OrderByDescending(l => l.PerformedAt);
        }
    }
}
