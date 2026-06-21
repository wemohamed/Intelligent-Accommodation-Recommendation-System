using ChaletBooking.Core.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChaletBooking.Core.Entities
{
    public class Coupon
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Code { get; set; }

        [Required]
        public CouponType Type { get; set; }

        [Required]
        [Range(0.01, 10000, ErrorMessage = "Value must be greater than 0.")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Value { get; set; } // Use decimal for currency/percentage precision

        [MaxLength(255)]
        public string? Description { get; set; }

        [Range(0, 100000)]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal MinAmount { get; set; } = 0;

        [Required]
        public bool IsActive { get; set; } = true;

        public DateTime? ExpiryDate { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int? UsageLimit { get; set; }
    }
}