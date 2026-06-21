using ChaletBooking.Core.Entities;

namespace ChaletBooking.Web.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalBookings { get; set; }
        public int TotalChalets { get; set; }
        public int AvailableChalets { get; set; }
        public int PendingReservations { get; set; }
        public int ConfirmedReservations { get; set; }
        public int CompletedReservations { get; internal set; }
        public int Cancellations { get; set; }
        public decimal TotalRevenue { get; set; }
        public int UpcomingCheckIns { get; set; }
        public int PendingReceiptReviews { get; set; }
        public List<Booking> RecentBookings { get; set; }
        public List<Booking> ExpiringPendingBookings { get; set; }
        public List<TopChaletViewModel> TopChalets { get; set; }
    }

    public class TopChaletViewModel
    {
        public int ChaletId { get; set; }
        public string ChaletName { get; set; }
        public int BookingsCount { get; set; }
        public double OccupancyRate { get; set; }
    }
}