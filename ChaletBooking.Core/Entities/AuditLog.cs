using System;
using System.ComponentModel.DataAnnotations;

namespace ChaletBooking.Core.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string EntityType { get; set; }

        public int EntityId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Action { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? PerformedBy { get; set; }

        public DateTime PerformedAt { get; set; }
    }
}
