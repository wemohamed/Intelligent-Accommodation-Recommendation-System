using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using ChaletBooking.Core.Utilities;

namespace ChaletBooking.Core.Entities
{
    public class BookingSecurityDeposit
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Booking")]
        public int BookingId { get; set; }

        [ValidateNever]
        public Booking? Booking { get; set; }

        // Deposit amount
        [Required]
        [Column(TypeName = "decimal(10,3)")]
        public decimal Amount { get; set; }

        // Refund status - using enum from SD.cs
        [Required]
        public RefundStatus Status { get; set; } = RefundStatus.Pending;

        // Existing fields
        public DateTime? RefundedAt { get; set; }
        public string? Notes { get; set; }
        public string? ProcessedBy { get; set; }
        public string? ReceiptUrl { get; set; }

        // SIPG Refund tracking
        [StringLength(100)]
        public string? SipgRefundReferenceNo { get; set; }

        [Column(TypeName = "decimal(10,3)")]
        public decimal? RefundedAmount { get; set; }

        // SIPG Response details
        [StringLength(50)]
        public string? SipgRefundStatus { get; set; }

        [StringLength(500)]
        public string? SipgRefundReason { get; set; }

        [StringLength(50)]
        public string? SipgRefundErrorCode { get; set; }

        // Timestamps
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}