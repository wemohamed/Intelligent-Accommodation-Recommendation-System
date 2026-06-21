using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChaletBooking.Core.Entities
{
    public class BookingAddOnSelection
    {
        [Key]
        public int Id { get; set; }

        public int BookingId { get; set; }

        [Required]
        public int AddOnId { get; set; }

        [Required]
        public int Quantity { get; set; } = 1;

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalPrice { get; set; }

        // Payment tracking
        public bool IsPaid { get; set; } = false;
        public DateTime? PaymentDate { get; set; }
        public int? PaymentId { get; set; }

        [ForeignKey("BookingId")]
        public Booking Booking { get; set; }

        [ForeignKey("AddOnId")]
        public AddOn AddOn { get; set; }

        [ForeignKey("PaymentId")]
        public DinnerPayment Payment { get; set; }
        public DateTime Date { get; set; }
    }
}