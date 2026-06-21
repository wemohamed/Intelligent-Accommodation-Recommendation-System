using ChaletBooking.Core.Entities;

namespace ChaletBooking.Web.ViewModels
{
    public class BookingDetailsVM
    {
        public Booking Booking { get; set; }
        public Payment? Payment { get; set; }
        public MealSelectionViewModel? MealSelection { get; set; }
        public IEnumerable<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    }
}
