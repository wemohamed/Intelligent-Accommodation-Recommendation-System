namespace ChaletBooking.Web.Services.Interface
{
    public interface IBookingService
    {
        void CleanupExpiredBookings();
        void CompletePastBookings();
    }
}
