using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ChaletBooking.Core.Entities
{
    // Legacy entity for linking dinner options to bookings with payment tracking - To be deprecated
    public class BookingDinnerOption
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int DinnerOptionId { get; set; }
        public int PlateCount { get; set; }

        [ForeignKey("BookingId")]
        public Booking Booking { get; set; }

        [ForeignKey("DinnerOptionId")]
        public DinnerOption DinnerOption { get; set; }

        // Payment tracking fields
        public bool IsPaid { get; set; } = false;

        public DateTime? PaymentDate { get; set; }

        public int? DinnerPaymentId { get; set; }

        [ForeignKey("DinnerPaymentId")]
        public DinnerPayment DinnerPayment { get; set; }
    }
}
