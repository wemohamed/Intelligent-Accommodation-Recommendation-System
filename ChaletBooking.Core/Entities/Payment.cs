using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ChaletBooking.Core.Entities;

public class Payment
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("Booking")]
    public int BookingId { get; set; }

    // SIPG Order ID (max 25 characters as per SIPG specs)
    [MaxLength(25)]
    public string SipgOrderId { get; set; } = string.Empty;

    // SIPG Tracking ID (unique reference from SIPG)
    [MaxLength(50)]
    public string? SipgTrackingId { get; set; }

    // Bank Reference Number (approval code, etc.)
    [MaxLength(70)]
    public string? BankRefNo { get; set; }

    // Payment Status (using SIPG status values)
    // Possible values: Invalid, Initiated, Aborted, Awaited, Successful, Shipped, Cancelled, Refunded, Unsuccessful, Timeout
    [MaxLength(15)]
    public string PaymentStatus { get; set; } = "Initiated";

    // Amount with 3 decimal places (OMR format)
    [Column(TypeName = "decimal(10, 3)")]
    public decimal Amount { get; set; }

    // Payment mode (Credit card, Debit card, etc.)
    [MaxLength(20)]
    public string? PaymentMode { get; set; }

    // Card information
    [MaxLength(100)]
    public string? CardName { get; set; } // Visa, Mastercard, etc.

    // Status details from SIPG
    [MaxLength(10)]
    public string? StatusCode { get; set; }

    [MaxLength(200)]
    public string? StatusMessage { get; set; }

    [MaxLength(200)]
    public string? FailureMessage { get; set; }

    // Currency (always OMR for SIPG)
    [MaxLength(3)]
    public string Currency { get; set; } = "OMR";

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // SIPG Transaction timestamps
    public DateTime? TransactionDate { get; set; }
    public DateTime? OrderDateTime { get; set; }

    // Navigation properties
    [ValidateNever]
    public Booking Booking { get; set; } = null!;

    // Review token for booking access
    [MaxLength(50)]
    public string? ReviewToken { get; set; }

    // Helper methods
    public bool IsSuccessful => PaymentStatus?.ToLower() == "successful";
    public bool IsFailed => PaymentStatus?.ToLower() == "unsuccessful";
    public bool IsCancelled => PaymentStatus?.ToLower() == "aborted" || PaymentStatus?.ToLower() == "cancelled";
    public bool IsPending => PaymentStatus?.ToLower() == "initiated" || PaymentStatus?.ToLower() == "awaited";

    // Added for sending payment details to guests. Used instead of generating new order
    // To store the encrypted request, reuse it later safely in ProcessAdditionalPayment()
    [MaxLength(5000)]
    public string? SipgEncryptedRequest { get; set; }

    // Refund details
    public string? RefundReferenceNo { get; set; }
    [Column(TypeName = "decimal(10, 3)")]
    public decimal? RefundAmount { get; set; }
    public DateTime? RefundDate { get; set; }
    public string? RefundStatus { get; set; }
    public string? RefundReason { get; set; }

}