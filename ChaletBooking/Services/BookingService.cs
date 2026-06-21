using Microsoft.Extensions.Logging;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Web.Services.Interface;

namespace ChaletBooking.Web.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<BookingService> _logger;

        public BookingService(IUnitOfWork unitOfWork,
                              IWebHostEnvironment webHostEnvironment,
                              ILogger<BookingService> logger)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        public void CleanupExpiredBookings()
        {
            var expiredBookings = _unitOfWork.Booking.GetAll(b =>
                (b.Status == BookingStatus.Pending || b.Status == BookingStatus.PaymentProcessing || b.Status == BookingStatus.PaymentPending ||
                    b.Status == BookingStatus.PaymentFailed) &&
                    b.PendingExpiresAt != null && b.PendingExpiresAt <= DateTime.UtcNow).ToList();
            // NOTE: AwaitingPaymentVerification is intentionally excluded -- admin is reviewing the receipt,
            // so these bookings must not be auto-cancelled regardless of expiry time.

            foreach (var booking in expiredBookings)
            {
                // _logger.LogInformation("Cleaning up expired booking ID {BookingId} for Chalet {ChaletName}, Dates {StartDate} - {EndDate}", booking.Id, booking.Chalet.Name, booking.CheckInDate, booking.CheckOutDate); // Log before actions

                // Remove temporary ID image file if it exists
                if (!string.IsNullOrEmpty(booking.IdImageUrl) && booking.IdImageUrl.Contains("/temp/"))
                {
                    var tempFilePath = Path.Combine(_webHostEnvironment.WebRootPath, booking.IdImageUrl.TrimStart('/'));
                    if (File.Exists(tempFilePath))
                    {
                        try
                        {
                            File.Delete(tempFilePath);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to delete temp file for booking ID {BookingId}", booking.Id);
                        }
                    }
                }
                booking.Status = BookingStatus.Cancelled;
                booking.UpdatedAt = DateTime.UtcNow;
                booking.Notes = "Incomplete -- غير مكتمل";

                _unitOfWork.Booking.Update(booking);
            }

            if (expiredBookings.Any())
            {
                _unitOfWork.Save();
                _logger.LogInformation("Cancelled {BookingCount} expired bookings.", expiredBookings.Count); // Log summary after save
            }
        }

        public void CompletePastBookings()
        {
            var nowUtc = DateTime.UtcNow;
            var omanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arabian Standard Time");

            var pastBookings = _unitOfWork.Booking.GetAll(includeProperties: "Chalet", tracked: false)
                .Where(b => b.Status == BookingStatus.Confirmed)
                .AsEnumerable()
                .Where(b =>
                {
                    DateTime localCheckoutDateTime;

                    if (b.BookingMode == BookingMode.EveningSlot)
                    {
                        // Times are stored directly in CheckOutDate — use as-is (Oman local time)
                        localCheckoutDateTime = b.CheckOutDate;
                    }
                    else
                    {
                        // FullDay: checkout time is on the Chalet entity
                        if (b.Chalet?.CheckOutTime == null)
                            return false;
                        localCheckoutDateTime = b.CheckOutDate.Date.Add(b.Chalet.CheckOutTime.ToTimeSpan());
                    }

                    var chaletCheckoutUtc = TimeZoneInfo.ConvertTimeToUtc(localCheckoutDateTime, omanTimeZone);
                    return nowUtc >= chaletCheckoutUtc;
                })
                .ToList();

            foreach (var booking in pastBookings)
            {
                booking.Chalet = null; // To resolve the ef core tracking error

                booking.Status = BookingStatus.Completed;
                booking.UpdatedAt = nowUtc;
                _unitOfWork.Booking.Update(booking);
            }

            if (pastBookings.Any())
            {
                _unitOfWork.Save();
                _logger.LogInformation("Marked {BookingCount} past bookings as completed.", pastBookings.Count);
            }
        }
    }

}
