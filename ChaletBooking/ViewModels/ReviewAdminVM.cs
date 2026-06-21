using ChaletBooking.Core.Entities;

namespace ChaletBooking.Web.ViewModels
{
    public class ReviewAdminVM
    {
        public ChaletReview Review { get; set; }
        public string? ReplyText { get; set; }
    }
}
