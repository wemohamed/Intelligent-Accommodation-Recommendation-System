using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ChaletBooking.Core.Utilities;
using System.Text.Json.Serialization;

namespace ChaletBooking.Core.Entities
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public int ChaletId { get; set; }
        [ForeignKey("ChaletId")]
        [ValidateNever]
        public Chalet Chalet { get; set; }

        [Required]
        [Display(Name = "Check-in Date")]
        public DateTime CheckInDate { get; set; }

        [Required]
        [Display(Name = "Check-out Date")]
        public DateTime CheckOutDate { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Name")]
        public string GuestName { get; set; }

        [EmailAddress]
        [Display(Name = "Email")]
        public string? GuestEmail { get; set; }

        [Required]
        [Phone]
        [Display(Name = "Phone Number")]
        public string GuestPhone { get; set; }

        [Required]
        [Display(Name = "Number of Guests")]
        public int NumberOfGuests { get; set; }
        public int? NumberOfChildren { get; set; }


        [Required]
        [Display(Name = "ID Number")]
        public string IdNumber { get; set; }

        [Display(Name = "ID Image")]
        [AllowedExtensions(new string[] { ".jpg", ".jpeg", ".png", ".webp" })]
        [MaxFileSize(5 * 1024 * 1024)] // 5MB
        [ValidateNever]
        public string? IdImageUrl { get; set; }

        [ValidateNever]
        public ICollection<BookingDinnerOption> BookingDinnerOptions { get; set; }
        [ValidateNever]
        public ICollection<BookingMealSelection> BookingMealSelections { get; set; } = new List<BookingMealSelection>();
        [ValidateNever]
        public ICollection<BookingAddOnSelection> BookingAddOnSelections { get; set; } = new List<BookingAddOnSelection>();

        [Required]
        public BookingStatus Status { get; set; }

        public string? Notes { get; set; }
        public string? AdminNotes { get; set; }

        [Required]
        [Display(Name = "Total Price")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalPrice { get; set; }

        public bool WasOverridden { get; set; } = false;
        [Column(TypeName = "decimal(10, 3)")]
        public decimal? OverriddenBasePrice { get; set; } // Price before security deposit

        [Required(ErrorMessage ="To continue the booking process, you must agree to the terms & Conditions")]
        public bool AgreeToTerms { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? PendingExpiresAt { get; set; }
        public bool? IsManual { get; set; } = false;

        [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100.")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Discount { get; set; }
        public string? ConfirmationToken { get; set; }
        public string? ReviewToken { get; set; }
        public bool IsFromBookingCom { get; set; } = false;
        public string? Uid { get; set; } // Unique ID from external booking provider
        public BookingSource? BookingSource { get; set; }
        public DateTime? PaymentTokenExpiresAt { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalPaid { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal SecurityDepositAmount { get; set; }

        public string? CouponCode { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal OriginalPrice { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal CouponDiscount { get; set; }

        public InspectionStatus InspectionStatus { get; set; } = InspectionStatus.Pending;
        public string? InspectionNotes { get; set; }
        public DateTime? InspectedAt { get; set; }
        public string? InspectedBy { get; set; }
        public RefundStatus RefundStatus { get; set; } = RefundStatus.Pending;

        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }
        public DateTime PaymentDate { get; set; }

        [AllowedExtensions(new string[] { ".jpg", ".jpeg", ".png", ".webp" })]
        [ValidateNever]
        public List<string>? InspectionImageUrls { get; set; }

        [ValidateNever]
        [JsonIgnore]
        public ICollection<BookingSecurityDeposit>? SecurityDeposits { get; set; }

        public BookingMode BookingMode { get; set; } = BookingMode.FullDay;

        /// <summary>Chalet price component before any discount. Used for price breakdown display.</summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal ChaletBasePrice { get; set; }

        /// <summary>Total meals price component. Used for price breakdown display.</summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal MealsTotal { get; set; }

        // --- Payment Method ---
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.OnlineGateway;

        // Manual Transfer: uploaded receipt image URL
        public string? PaymentReceiptUrl { get; set; }

        // Admin payment verification tracking
        public DateTime? PaymentVerifiedAt { get; set; }
        public string? PaymentVerifiedBy { get; set; }
        public string? PaymentRejectionReason { get; set; }

        // --- Initial/Partial Payment ---
        public bool IsPartialPayment { get; set; } = false;

        /// <summary>Amount charged upfront (initial or full). Snapshot — does not change if TotalPrice is later modified.</summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal InitialPaymentAmount { get; set; }

        /// <summary>TotalPrice - InitialPaymentAmount at time of booking. Stored for audit; set to 0 once collected.</summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal RemainingBalance { get; set; }

        public DateTime? RemainingPaymentCollectedAt { get; set; }
        public string? RemainingPaymentCollectedBy { get; set; }
    }
}
