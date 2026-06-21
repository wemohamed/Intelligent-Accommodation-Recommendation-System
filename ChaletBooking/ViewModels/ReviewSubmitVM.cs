using System.ComponentModel.DataAnnotations;

namespace ChaletBooking.Web.ViewModels
{
    public class ReviewSubmitVM
    {
        [Required]
        public int ChaletId { get; set; }

        public int? BookingId { get; set; }

        [Required, MaxLength(100)]
        public string GuestName { get; set; }

        [Required, Range(1, 5)]
        public int Rating { get; set; }

        [Required, MaxLength(2000)]
        public string ReviewText { get; set; }
    }
}
