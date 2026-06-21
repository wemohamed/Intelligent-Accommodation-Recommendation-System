using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;

namespace ChaletBooking.Web.ViewModels
{
    /// <summary>
    /// ViewModel for the BookingManagement Index view
    /// Contains the list of bookings and filter options
    /// </summary>
    public class BookingManagementVM
    {
        public IEnumerable<Booking> Bookings { get; set; }
        public List<SelectListItem> StatusOptions { get; set; }
        public string SelectedStatus { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int PendingReceiptReviews { get; set; }
    }
}