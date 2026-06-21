using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChaletBooking.Core.Entities
{
    public class BookingMealSelection
    {
        [Key]
        public int Id { get; set; }

        public int BookingId { get; set; }

        [Required]
        public DateTime Date { get; set; } // Which day of stay

        public int? BreakfastTypeId { get; set; }
        public int? DinnerTypeId { get; set; }

        // Payment tracking
        public bool IsPaid { get; set; } = false;
        public DateTime? PaymentDate { get; set; }
        public int? PaymentId { get; set; }

        [ForeignKey("BookingId")]
        public Booking Booking { get; set; }

        [ForeignKey("BreakfastTypeId")]
        public MealType BreakfastType { get; set; }

        [ForeignKey("DinnerTypeId")]
        public MealType DinnerType { get; set; }

        [ForeignKey("PaymentId")]
        public DinnerPayment Payment { get; set; }

        public bool IsBreakfastPaid { get; set; } = false;
        public bool IsDinnerPaid { get; set; } = false;
        public int? BreakfastPaymentId { get; set; }
        public int? DinnerPaymentId { get; set; }
        public DateTime? BreakfastPaymentDate { get; set; }
        public DateTime? DinnerPaymentDate { get; set; }
    }
}