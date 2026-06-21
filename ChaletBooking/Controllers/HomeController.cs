using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Models;
using ChaletBooking.Web.Controllers;
using ChaletBooking.Web.ViewModels;
using ChaletBooking.Web.Services.Interface;
using System.Diagnostics;
using System.Drawing;

namespace ChaletBooking.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRecommendationService _recommendationService;

        public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork, IRecommendationService recommendationService) : base(unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _recommendationService = recommendationService;
        }

        public IActionResult Index()
        {
            var chalets = _unitOfWork.Chalet.GetAll(tracked: false).ToList();
            var ratings = _recommendationService.GetRatingSnapshots(chalets.Select(c => c.Id));
            
            // Sort all chalets competitively based on their recommendation score
            var orderedChalets = chalets
                .OrderByDescending(c => ratings.TryGetValue(c.Id, out var r) ? r.Score : 0)
                .ToList();

            return View(new HomeIndexVM
            {
                AllChalets = orderedChalets,
                Recommended = _recommendationService.GetRecommended(4),
                Ratings = ratings
            });
        }

        public IActionResult Details(int? chaletId)
        {
            if (chaletId == null || chaletId == 0)
            {
                return NotFound();
            }

            var chalet = _unitOfWork.Chalet.Get(
                u => u.Id == chaletId,
                includeProperties: "ChaletAmenities.Amenity,ChaletMainAmenities.MainAmenity",
                tracked: false);

            if (chalet == null)
            {
                return NotFound();
            }

            var contactInfo = _unitOfWork.ContactInfo.Get(null, tracked: false);

            var viewModel = new DetailsViewVM
            {
                Chalet = chalet,
                Amenities = chalet.ChaletAmenities.Select(ca => ca.Amenity),
                MainAmenities = chalet.ChaletMainAmenities.Select(cma => cma.MainAmenity),
                ContactInfo = contactInfo
            };

            return View(viewModel);
        }

        public IActionResult Chalets()
        {
            var chalets = _unitOfWork.Chalet.GetAll(tracked: false).ToList();
            var recommended = _recommendationService.GetRecommended(6);
            var ratings = _recommendationService.GetRatingSnapshots(chalets.Select(c => c.Id));
            return View(new HomeIndexVM
            {
                AllChalets = chalets,
                Recommended = recommended,
                Ratings = ratings
            });
        }

        public IActionResult Gallery()
        {
            IEnumerable<Chalet> chalets = _unitOfWork.Chalet.GetAll(tracked: false);
            return View(chalets);
        }

        public IActionResult ContactUs()
        {
            return View();
        }

        public IActionResult Terms()
        {
            var termsConditions = _unitOfWork.TermsConditions.Get(null);
            return View(termsConditions);
        }

        public IActionResult Privacy()
        {
            var Privacy = _unitOfWork.TermsConditions.Get(null);
            return View(Privacy);
        }

        [Route("Restaurant")]
        public async Task<IActionResult> Restaurant()
        {
            try
            {
                var yesterday = DateTime.Today.AddDays(-1);
                var today = DateTime.Today;
                var tomorrow = today.AddDays(1);

                var bookings = _unitOfWork.Booking.GetAll(
                    filter: b => b.Status == BookingStatus.Confirmed &&
                                 b.CheckInDate.Date <= tomorrow &&
                                 b.CheckOutDate.Date >= yesterday,
                    includeProperties: "Chalet",
                    tracked: false
                )
                .OrderBy(b => b.CheckInDate)
                .ThenBy(b => b.Id)
                .ToList();

                if (!bookings.Any())
                    return View(new List<Booking>());

                var bookingIds = bookings.Select(b => b.Id).ToList();

                // Retrieve related data using repositories instead of context
                var mealSelections = _unitOfWork.BookingMealSelection.GetAll(
                    filter: ms => bookingIds.Contains(ms.BookingId),
                    tracked: false,
                    splitQuery: true,
                    ms => ms.BreakfastType,
                    ms => ms.DinnerType
                ).ToList();

                var addOnSelections = _unitOfWork.BookingAddOnSelection.GetAll(
                    filter: aos => bookingIds.Contains(aos.BookingId),
                    tracked: false,
                    splitQuery: true,
                    aos => aos.AddOn
                ).ToList();

                // Group them for mapping
                var mealsByBooking = mealSelections
                    .GroupBy(ms => ms.BookingId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var addOnsByBooking = addOnSelections
                    .GroupBy(aos => aos.BookingId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                // Attach related entities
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

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
