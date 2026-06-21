using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Core.Entities;
using ChaletBooking.Web.ViewModels;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using ChaletBooking.Models;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Get dashboard metrics
            var dashboardVM = new DashboardViewModel
            {
                TotalBookings = await _context.Bookings.CountAsync(),
                TotalChalets = await _context.Chalets.CountAsync(),
                AvailableChalets = await GetAvailableChaletsCount(),
                PendingReservations = await _context.Bookings
                    .Where(b => b.Status == BookingStatus.Pending)
                    .CountAsync(),
                ConfirmedReservations = await _context.Bookings
                    .Where(b => b.Status == BookingStatus.Confirmed)
                    .CountAsync(),
                CompletedReservations = await _context.Bookings
                    .Where(b => b.Status == BookingStatus.Completed)
                    .CountAsync(),
                Cancellations = await _context.Bookings
                    .Where(b => b.Status == BookingStatus.Cancelled)
                    .CountAsync(),
                TotalRevenue = await _context.Bookings
                    .Where(b => b.Status == BookingStatus.Completed)
                    .SumAsync(b => b.TotalPrice - b.SecurityDepositAmount),
                UpcomingCheckIns = await _context.Bookings
                    .Where(b => b.Status == BookingStatus.Confirmed &&
                           b.CheckInDate.Date >= DateTime.Today &&
                           b.CheckInDate.Date <= DateTime.Today.AddDays(7))
                    .CountAsync(),
                PendingReceiptReviews = await _context.Bookings
                    .Where(b => b.Status == BookingStatus.AwaitingPaymentVerification)
                    .CountAsync(),

                // Get recent bookings with related chalets
                RecentBookings = await _context.Bookings
                    .Include(b => b.Chalet)
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(10)
                    .ToListAsync(),

                // Get expiring pending bookings
                ExpiringPendingBookings = await _context.Bookings
                    .Include(b => b.Chalet)
                    .Where(b => b.Status == BookingStatus.Pending &&
                           b.PendingExpiresAt.HasValue &&
                           b.PendingExpiresAt.Value.Date <= DateTime.Today.AddDays(1))
                    .ToListAsync()
            };

            // First, retrieve the top chalets by confirmed booking count without occupancy rate
            bool isArabicDash = System.Globalization.CultureInfo.CurrentCulture.Name.StartsWith("ar");
            var topChaletsData = await _context.Chalets
                .Select(c => new
                {
                    ChaletId = c.Id,
                    ChaletName = c.Name,
                    ChaletNameAr = c.NameAr,
                    BookingsCount = c.Bookings.Count(b => b.Status == BookingStatus.Completed || b.Status == BookingStatus.Confirmed)
                })
                .OrderByDescending(c => c.BookingsCount)
                .Take(5)
                .ToListAsync();

            // Now, compute the occupancy rate for each top chalet asynchronously
            var topChaletsWithOccupancy = new List<TopChaletViewModel>();
            foreach (var chalet in topChaletsData)
            {
                var occupancyRate = await CalculateOccupancyRateAsync(chalet.ChaletId, _context);
                topChaletsWithOccupancy.Add(new TopChaletViewModel
                {
                    ChaletId = chalet.ChaletId,
                    ChaletName = isArabicDash && !string.IsNullOrEmpty(chalet.ChaletNameAr) ? chalet.ChaletNameAr : chalet.ChaletName,
                    BookingsCount = chalet.BookingsCount,
                    OccupancyRate = occupancyRate
                });
            }

            dashboardVM.TopChalets = topChaletsWithOccupancy;

            return View(dashboardVM);
        }

        public async Task<IActionResult> TodaysBookings()
        {
            try
            {
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);

                var bookings = await _context.Bookings
                    .AsNoTracking()
                    .Include(b => b.Chalet)
                    .Where(b => b.Status == BookingStatus.Confirmed &&
                                b.CheckInDate.Date >= today &&
                                b.CheckInDate.Date <= tomorrow)
                    .OrderBy(b => b.CheckInDate)
                    .ThenBy(b => b.Id)
                    .ToListAsync();

                if (!bookings.Any())
                {
                    return View(new List<Booking>());
                }

                var bookingIds = bookings.Select(b => b.Id).ToList();

                // Load meal selections in a single query
                var mealSelections = await _context.BookingMealSelections
                    .AsNoTracking()
                    .Include(ms => ms.BreakfastType)
                    .Include(ms => ms.DinnerType)
                    .Where(ms => bookingIds.Contains(ms.BookingId))
                    .ToListAsync();

                // Load add-on selections in a single query
                var addOnSelections = await _context.BookingAddOnSelections
                    .AsNoTracking()
                    .Include(aos => aos.AddOn)
                    .Where(aos => bookingIds.Contains(aos.BookingId))
                    .ToListAsync();

                // Group the related data by booking ID for efficient lookup
                var mealsByBooking = mealSelections
                    .GroupBy(ms => ms.BookingId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var addOnsByBooking = addOnSelections
                    .GroupBy(aos => aos.BookingId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                // Assign the related data to bookings
                foreach (var booking in bookings)
                {
                    booking.BookingMealSelections = mealsByBooking.GetValueOrDefault(booking.Id, new List<BookingMealSelection>());
                    booking.BookingAddOnSelections = addOnsByBooking.GetValueOrDefault(booking.Id, new List<BookingAddOnSelection>());
                }

                return View(bookings);
            }
            catch (Exception ex)
            {
                return View("Error", new ErrorViewModel { });
            }
        }

        private async Task<int> GetAvailableChaletsCount()
        {
            // Get all chalets
            var totalChalets = await _context.Chalets.CountAsync();

            // Get chalets with active bookings (today's date falls between check-in and check-out)
            var currentlyBookedChalets = await _context.Bookings
                .Where(b => b.Status == BookingStatus.Confirmed &&
                       DateTime.Today >= b.CheckInDate.Date &&
                       DateTime.Today <= b.CheckOutDate.Date)
                .Select(b => b.ChaletId)
                .Distinct()
                .CountAsync();

            return totalChalets - currentlyBookedChalets;
        }

        private static async Task<double> CalculateOccupancyRateAsync(int chaletId, ApplicationDbContext context)
        {
            var startDate = DateTime.Today.AddDays(-30);
            var endDate = DateTime.Today;  // End is today (inclusive)
            int totalDays = 31; // 30 days + today

            // Get all relevant bookings
            var bookings = await context.Bookings
                .Where(b => b.ChaletId == chaletId &&
                            (b.Status == BookingStatus.Completed || b.Status == BookingStatus.Confirmed) &&
                            b.CheckInDate <= endDate && b.CheckOutDate >= startDate)
                .Select(b => new
                {
                    EffectiveStartDate = b.CheckInDate > startDate ? b.CheckInDate : startDate,
                    EffectiveEndDate = b.CheckOutDate < endDate ? b.CheckOutDate : endDate
                })
                .ToListAsync();

            // Count actual occupied days
            var occupiedDates = new HashSet<DateTime>();

            foreach (var booking in bookings)
            {
                for (var date = booking.EffectiveStartDate; date <= booking.EffectiveEndDate; date = date.AddDays(1))
                {
                    occupiedDates.Add(date.Date);
                }
            }

            double occupancyRate = (double)occupiedDates.Count / totalDays * 100;
            return occupancyRate;
        }

    }
}
