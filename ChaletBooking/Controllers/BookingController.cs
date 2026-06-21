using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Models;
using ChaletBooking.Web.Services;
using ChaletBooking.Web.Services.Interface;
using ChaletBooking.Web.Utilities;
using ChaletBooking.Web.ViewModels;

namespace ChaletBooking.Web.Controllers
{
    public class BookingController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IBookingService _bookingService;
        private readonly SipgService _sipgService;
        private readonly ILogger<BookingController> _logger;
        private readonly WebUtilities _webUtilities;
        private readonly WebUtilities.SmsalaSmsService _smsalaSmsService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWhatsAppTemplateService _whatsAppTemplateService;
        private readonly IMessageQueueService _messageQueue;
        private readonly ISiteConfigurationService _siteConfigService;
        private readonly IMemoryCache _memoryCache;
        private const int PENDING_TIMEOUT_MINUTES = 10;

        public BookingController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment, IBookingService bookingService,
            ILogger<BookingController> logger, SipgService sipgService, WebUtilities webUtilities, WebUtilities.SmsalaSmsService smsalaSmsService
            , UserManager<IdentityUser> userManager, IWhatsAppTemplateService whatsAppTemplateService, IMessageQueueService messageQueue,
            ISiteConfigurationService siteConfigService, IMemoryCache memoryCache) : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _bookingService = bookingService;
            _logger = logger;
            _sipgService = sipgService;
            _webUtilities = webUtilities;
            _smsalaSmsService = smsalaSmsService;
            _userManager = userManager;
            _whatsAppTemplateService = whatsAppTemplateService;
            _messageQueue = messageQueue;
            _siteConfigService = siteConfigService;
            _memoryCache = memoryCache;
        }

        /// <summary>
        /// GET: /Booking/CreateBooking
        /// Displays the booking form.
        /// Supports three scenarios:
        /// 1. General "Book Now" with no preselection.
        /// 2. Chalet details page with a preselected chalet.
        /// 3. Calendar click on an available event (preselecting both chalet and dates).
        /// </summary>
        [HttpGet]
        public IActionResult CreateBooking(int? chaletId, DateTime? checkIn, DateTime? checkOut, int? bookingId = null)
        {
            try
            {               
                _bookingService.CleanupExpiredBookings();
                
                BookingVM bookingVM;
                var currentCulture = CultureInfo.CurrentCulture.Name;

                if (bookingId.HasValue && bookingId.Value > 0)
                {
                    var existingBooking = _unitOfWork.Booking.Get(
                        b => b.Id == bookingId.Value,
                        includeProperties: "Chalet,BookingDinnerOptions.DinnerOption,BookingMealSelections.BreakfastType,BookingMealSelections.DinnerType,BookingAddOnSelections.AddOn",
                        tracked: false);

                    if (existingBooking == null)
                    {
                        _logger.LogWarning("Booking with ID {BookingId} not found during edit mode.", bookingId);
                        return NotFound("Booking not found.");
                    }

                    bookingVM = BuildBookingVmFromDb(existingBooking);
                    ViewBag.IsEdit = true;

                    if (bookingVM.Chalet != null)
                    {
                        bookingVM.PreselectedChaletName = currentCulture.StartsWith("ar")
                            ? bookingVM.Chalet.NameAr
                            : bookingVM.Chalet.Name;
                    }

                    PopulateViewModelCollections(bookingVM);

                    _logger.LogInformation("Loaded existing booking for editing. Booking ID: {BookingId}, Chalet ID: {ChaletId}",
                        bookingVM.Booking.Id, bookingVM.Chalet?.Id);
                }

                else
                {
                    ViewBag.IsEdit = false;
                    // Initialize a new booking
                    bookingVM = new BookingVM
                    {
                        Booking = new Booking
                        {
                            CheckInDate = checkIn ?? DateTime.Today,
                            CheckOutDate = checkOut ?? DateTime.Today.AddDays(1),
                            Status = BookingStatus.Pending,
                            PendingExpiresAt = DateTime.UtcNow.AddMinutes(PENDING_TIMEOUT_MINUTES)
                        },
                        Chalet = new Chalet(),
                        DinnerOptions = new List<DinnerOption>()
                    };

                    // Handle preselected chalet if provided
                    if (chaletId.HasValue)
                    {
                        var chalet = _unitOfWork.Chalet.Get(c => c.Id == chaletId.Value, tracked: false);
                        if (chalet == null)
                        {
                            _logger.LogWarning("Chalet with ID {ChaletId} not found for new booking.", chaletId.Value);
                            return NotFound("Chalet not found.");
                        }
                        if (currentCulture.StartsWith("ar"))
                        {
                            bookingVM.Chalet = chalet;
                            bookingVM.PreselectedChaletName = chalet.NameAr;
                        }
                        else
                        {
                            bookingVM.Chalet = chalet;
                            bookingVM.PreselectedChaletName = chalet.Name;
                        }
                    }
                    else
                    {
                        // Populate chalet dropdown if no chalet is preselected
                        var isArabic = CultureInfo.CurrentUICulture.Name.StartsWith("ar");

                        var chalets = _unitOfWork.Chalet.GetAll(tracked: false);
                        bookingVM.ChaletList = chalets.Select(c => new SelectListItem
                        {
                            Value = c.Id.ToString(),
                            Text = isArabic ? c.NameAr : c.Name
                        }).ToList();
                    }

                    // Populate dinner options for selection
                    var dinnerOptions = _unitOfWork.DinnerOption.GetAll(tracked: false);
                    bookingVM.DinnerOptions = dinnerOptions.Select(d => new DinnerOption
                    {
                        Id = d.Id,
                        Name = d.Name,
                        NameAr = d.NameAr,
                        Description = d.Description,
                        DescriptionAr = d.DescriptionAr,
                        Price = d.Price,
                        ImageUrl = d.ImageUrl,
                        PlateCount = 0 // Default for new bookings
                    }).ToList();

                    // new meal logic for new booking
                    if (chaletId.HasValue)
                    {
                        // Only initialize meal selection if we have a specific chalet
                        bookingVM.MealSelection = InitializeMealSelection(chaletId.Value,
                                                                         bookingVM.Booking.CheckInDate,
                                                                         bookingVM.Booking.CheckOutDate);
                    }
                    else
                    {
                        // For dropdown selection, initialize empty or defer until chalet is selected
                        bookingVM.MealSelection = null; // Or create a minimal empty one
                    }

                    _logger.LogInformation("Initialized new booking. Chalet ID: {ChaletId}, CheckIn: {CheckIn}, CheckOut: {CheckOut}",
                        chaletId, bookingVM.Booking.CheckInDate, bookingVM.Booking.CheckOutDate);
                }

                var partyCoordinator = _unitOfWork.PartyCoordinator.GetAll(tracked: false).FirstOrDefault();
                bookingVM.PartyCoordinator = partyCoordinator;

                return View(bookingVM);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred in CreateBooking GET action. ChaletId: {ChaletId}");
                return View("Error", new ErrorViewModel { });
            }
        }

        /// <summary>
        /// POST: /Booking/ReviewBooking
        /// Processes the booking form submission by validating inputs, processing the file upload,
        /// checking availability, and calculating pricing.
        /// Instead of saving to the database immediately, it stores the processed ViewModel in TempData
        /// and redirects to the BookingReview GET action for user confirmation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ReviewBooking(BookingVM model, IFormFile? idImage)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    PopulateViewModelCollections(model);
                    return View("CreateBooking", model);
                }

                // File upload validation logic
                if (idImage != null)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                    var extension = Path.GetExtension(idImage.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("Booking.IdImageUrl", "Invalid file type. Allowed types: JPEG, PNG, WebP.");
                        PopulateViewModelCollections(model);
                        return View("CreateBooking", model);
                    }
                    if (idImage.Length > (5 * 1024 * 1024))
                    {
                        ModelState.AddModelError("Booking.IdImageUrl", "File size exceeds the 5MB limit.");
                        PopulateViewModelCollections(model);
                        return View("CreateBooking", model);
                    }

                    string wwwrootPath = _webHostEnvironment.WebRootPath;
                    string tempFolder = Path.Combine(wwwrootPath, "temp", "bookingIdImages");
                    if (!Directory.Exists(tempFolder))
                    {
                        Directory.CreateDirectory(tempFolder);
                    }
                    string fileName = $"temp_{Guid.NewGuid()}{extension}";
                    string filePath = Path.Combine(tempFolder, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        idImage.CopyTo(fileStream);
                    }
                    model.Booking.IdImageUrl = $"/temp/bookingIdImages/{fileName}";
                }
                else if (model.Booking.Id != 0)
                {
                    // For existing bookings, keep the existing image if no new one is uploaded
                    var existingBooking = _unitOfWork.Booking.Get(b => b.Id == model.Booking.Id);
                    if (existingBooking != null)
                    {
                        model.Booking.IdImageUrl = existingBooking.IdImageUrl;
                    }
                }

                // Date validation
                if (model.Booking.CheckOutDate <= model.Booking.CheckInDate)
                {
                    ModelState.AddModelError("", "Check-out date must be after the check-in date.");
                    PopulateViewModelCollections(model);
                    return View("CreateBooking", model);
                }

                // Time-range-aware conflict detection
                var chaletForConflict = _unitOfWork.Chalet.Get(c => c.Id == model.Chalet.Id, tracked: false);
                var conflictCandidates = _unitOfWork.Booking.GetAll(b =>
                    b.ChaletId == model.Chalet.Id &&
                    b.Id != model.Booking.Id &&
                    b.Status != BookingStatus.Cancelled)
                    .Where(b => b.Status != BookingStatus.Pending || b.CreatedAt.AddMinutes(PENDING_TIMEOUT_MINUTES) > DateTime.UtcNow)
                    .ToList();

                var isArabic = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
                if (chaletForConflict != null && HasTimeConflict(model.Booking, conflictCandidates, chaletForConflict))
                {
                    ModelState.AddModelError("", isArabic ? "الفترة المحددة غير متاحة. يرجى تعديل تواريخ الوصول أو المغادرة" :
                                  "The selected date range is not available. Please adjust your check-in or check-out dates.");
                    PopulateViewModelCollections(model);
                    return View("CreateBooking", model);
                }

                Coupon? appliedCoupon = null;
                if (!string.IsNullOrWhiteSpace(model.CouponCode))
                {
                    appliedCoupon = _unitOfWork.Coupon.Get(
                        c => c.Code == model.CouponCode && c.IsActive == true,
                        tracked: false);

                    if (appliedCoupon != null)
                    {
                        if (appliedCoupon.ExpiryDate.HasValue && appliedCoupon.ExpiryDate.Value < DateTime.Today)
                        {
                            ModelState.AddModelError("CouponCode", "This coupon has expired.");
                            model.CouponCode = null;
                            model.AppliedCoupon = null;
                        }
                        else if (appliedCoupon.StartDate.HasValue && model.Booking.CheckInDate.Date < appliedCoupon.StartDate.Value.Date)
                        {
                            ModelState.AddModelError("CouponCode", $"This coupon is valid for stays from {appliedCoupon.StartDate.Value:d} onwards.");
                            model.CouponCode = null;
                            model.AppliedCoupon = null;
                        }
                        else if (appliedCoupon.EndDate.HasValue && model.Booking.CheckInDate.Date > appliedCoupon.EndDate.Value.Date)
                        {
                            ModelState.AddModelError("CouponCode", $"This coupon is valid for stays until {appliedCoupon.EndDate.Value:d} only.");
                            model.CouponCode = null;
                            model.AppliedCoupon = null;
                        }
                        else if (appliedCoupon.UsageLimit.HasValue)
                        {
                            var usageCount = _unitOfWork.Booking.Count(b =>
                                b.CouponCode == appliedCoupon.Code &&
                                b.Status != BookingStatus.Cancelled);
                            if (usageCount >= appliedCoupon.UsageLimit.Value)
                            {
                                ModelState.AddModelError("CouponCode", "This coupon has reached its usage limit.");
                                model.CouponCode = null;
                                model.AppliedCoupon = null;
                            }
                            else
                            {
                                model.AppliedCoupon = appliedCoupon;
                            }
                        }
                        else
                        {
                            model.AppliedCoupon = appliedCoupon;
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("CouponCode", "Invalid coupon code.");
                        model.CouponCode = null;
                    }
                }

                model.Booking.ChaletId = model.Chalet.Id;

                var chalet = _unitOfWork.Chalet.Get(
                    c => c.Id == model.Chalet.Id,
                    includeProperties: "PriceAdjustments",
                    tracked: false);

                if (chalet == null)
                {
                    ModelState.AddModelError("", "Chalet not found.");
                    PopulateViewModelCollections(model);
                    return View("CreateBooking", model);
                }
                model.PreselectedChaletName = isArabic ? chalet.NameAr : chalet.Name;

                if (model.Booking.Id != 0)
                {
                    var existingBookingDinnerOptions = _unitOfWork.BookingDinnerOption.GetAll(
                        bdo => bdo.BookingId == model.Booking.Id).ToList();
                    if (existingBookingDinnerOptions.Any())
                    {
                        _unitOfWork.BookingDinnerOption.RemoveRange(existingBookingDinnerOptions);
                        _unitOfWork.Save();
                    }
                }

                model.Booking.BookingDinnerOptions = new List<BookingDinnerOption>();
                if (model.DinnerOptions != null)
                {
                    foreach (var dinnerOption in model.DinnerOptions.Where(d => d.PlateCount > 0))
                    {
                        model.Booking.BookingDinnerOptions.Add(new BookingDinnerOption
                        { 
                            DinnerOptionId = dinnerOption.Id,
                            PlateCount = dinnerOption.PlateCount
                        });
                    }
                }

                // NEW: Handle Meal Selection System
                if (model.MealSelection != null && model.MealSelection.UseNewMealSystem)
                {
                    // Clear existing selections before adding new ones
                    ClearExistingMealAndAddOnSelections(model);

                    model.Booking.BookingMealSelections = new List<BookingMealSelection>();
                    model.Booking.BookingAddOnSelections = new List<BookingAddOnSelection>();

                    foreach (var dailySelection in model.MealSelection.DailySelections)
                    {
                        // Safety net: evening slot bookings don't include breakfast
                        var breakfastId = model.Booking.BookingMode == BookingMode.EveningSlot
                            ? null
                            : dailySelection.SelectedBreakfastId;

                        if (breakfastId.HasValue || dailySelection.SelectedDinnerId.HasValue)
                        {
                            model.Booking.BookingMealSelections.Add(new BookingMealSelection
                            {
                                Date = dailySelection.Date,
                                BreakfastTypeId = breakfastId,
                                DinnerTypeId = dailySelection.SelectedDinnerId
                            });
                        }

                        if (dailySelection.SelectedAddOns != null)
                        {
                            foreach (var addon in dailySelection.SelectedAddOns.Where(a => a.Quantity > 0))
                            {
                                var dbAddOn = _unitOfWork.AddOn.Get(a => a.Id == addon.AddOnId);
                                if (dbAddOn != null)
                                {
                                    model.Booking.BookingAddOnSelections.Add(new BookingAddOnSelection
                                    {
                                        AddOnId = addon.AddOnId,
                                        Quantity = addon.Quantity,
                                        Date = dailySelection.Date
                                    });
                                }
                            }
                        }
                    }
                }

                PopulateViewModelCollections(model);
                var securityDeposit = model.Booking.BookingMode == BookingMode.EveningSlot
                    ? (chalet.EveningSlotSecurityDeposit ?? chalet.SecurityDepositAmount)
                    : chalet.SecurityDepositAmount;
                model.Booking.SecurityDepositAmount = securityDeposit;

                var dinnerOptionsList = model.DinnerOptions?.Where(d => d.PlateCount > 0).ToList() ?? new List<DinnerOption>();

                // Calculate without coupon for OriginalPrice
                var baseBreakdown = CalculatePriceBreakdown(model.Booking, chalet, dinnerOptionsList, null, model.MealSelection);

                // Calculate with coupon for final price
                var finalBreakdown = CalculatePriceBreakdown(model.Booking, chalet, dinnerOptionsList, appliedCoupon, model.MealSelection);

                model.Booking.ChaletBasePrice = baseBreakdown.ChaletPrice;
                model.Booking.MealsTotal = baseBreakdown.MealsTotal;
                model.Booking.OriginalPrice = baseBreakdown.Total + securityDeposit;
                model.Booking.TotalPrice = finalBreakdown.Total + securityDeposit;

                if (appliedCoupon != null)
                {
                    model.Booking.CouponCode = model.CouponCode;
                    model.Booking.CouponDiscount = baseBreakdown.Total - finalBreakdown.Total;
                }

                // Booking status and save
                model.Booking.Status = BookingStatus.Pending;
                model.Booking.CreatedAt = DateTime.UtcNow;
                model.Booking.PendingExpiresAt = DateTime.UtcNow.AddMinutes(PENDING_TIMEOUT_MINUTES);

                if (model.Booking.Id == 0)
                {
                    _unitOfWork.Booking.Add(model.Booking);
                }
                else
                {
                    _unitOfWork.Booking.Update(model.Booking);
                }
                if (model.Booking.Id > 0) // If it's an update
                {
                    TempData.Remove("BookingVM"); // Clear TempData since DB is now authoritative
                }
                model.Booking.ReviewToken = Guid.NewGuid().ToString("N");
                _unitOfWork.Save();

                //TempData["BookingVM"] = JsonConvert.SerializeObject(model, new JsonSerializerSettings
                //{
                //    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                //});

                return RedirectToAction(nameof(BookingReview), "Booking", new { area = "", id = model.Booking.Id, token = model.Booking.ReviewToken });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in ReviewBooking POST action.");
                ModelState.AddModelError("", "An unexpected error occurred while processing your booking. Please try again later.");
                PopulateViewModelCollections(model);
                return View("CreateBooking", model);
            }
        }

        /// <summary>
        /// GET: /Booking/BookingReview
        /// Retrieves the temporary booking data from TempData and renders the BookingReview view,
        /// where the user can review and confirm their booking before proceeding to payment.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> BookingReview(int id, string token)
        {
            try
            {
                if (string.IsNullOrEmpty(token))
                {
                    _logger.LogWarning("Attempted to access booking review without token");
                    return Unauthorized();
                }

                // --- CASE 1: Restore from TempData ---
                /*if (TempData["BookingVM"] is string json)
                {
                    var bookingVM = JsonConvert.DeserializeObject<BookingVM>(json);
                    TempData.Keep("BookingVM");

                    var booking = _unitOfWork.Booking.Get(b => b.Id == id && b.ReviewToken == token);
                    if (booking == null)
                    {
                        _logger.LogWarning("Invalid booking ID or token in BookingReview: {BookingId}", id);
                        return NotFound("Booking not found.");
                    }

                    // Refresh chalet if needed
                    bookingVM.Chalet = ReloadChalet(bookingVM.Chalet);

                    // Reload add-on details to restore Arabic names & other fields
                    ReloadAddOnsForTempData(bookingVM);

                    // Validate coupon and recalc price if expired
                    ValidateCoupon(bookingVM, booking);

                    return View(bookingVM);
                }*/

                // --- CASE 2: Build fresh from DB ---
                var existingBooking = _unitOfWork.Booking.Get(
                    b => b.Id == id && b.ReviewToken == token,
                    includeProperties: "Chalet,BookingDinnerOptions.DinnerOption");

                if (existingBooking == null)
                {
                    _logger.LogWarning("Booking not found for review. ID: {BookingId}", id);
                    return NotFound("Booking not found.");
                }

                var vm = BuildBookingVmFromDb(existingBooking);

                // Pass available payment methods for the selection UI
                var siteConfig = await _siteConfigService.GetConfigurationAsync();
                var availableMethods = new List<PaymentMethod>();
                if (siteConfig.IsOnlinePaymentEnabled) availableMethods.Add(PaymentMethod.OnlineGateway);
                if (siteConfig.IsCashOnArrivalEnabled) availableMethods.Add(PaymentMethod.CashOnArrival);
                if (siteConfig.IsManualTransferEnabled) availableMethods.Add(PaymentMethod.ManualTransfer);
                // Fallback: if none configured, default to online
                if (!availableMethods.Any()) availableMethods.Add(PaymentMethod.OnlineGateway);

                ViewBag.AvailablePaymentMethods = availableMethods;
                bool isAr = System.Globalization.CultureInfo.CurrentCulture.TwoLetterISOLanguageName == "ar";
                ViewBag.ManualPaymentInstructions = isAr ? siteConfig.ManualPaymentInstructionsAr : siteConfig.ManualPaymentInstructions;

                // --- Initial/Partial Payment config ---
                ViewBag.IsInitialPaymentEnabled = siteConfig.IsInitialPaymentEnabled;
                if (siteConfig.IsInitialPaymentEnabled)
                {
                    decimal initialAmount = CalculateInitialPaymentAmount(
                        existingBooking.TotalPrice, existingBooking.SecurityDepositAmount, siteConfig);
                    ViewBag.InitialPaymentAmount = initialAmount;
                    ViewBag.RemainingOnArrival = existingBooking.TotalPrice - initialAmount;
                }

                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in BookingReview GET. ID: {BookingId}", id);
                return View("Error", new ErrorViewModel { });
            }
        }

        /// <summary>
        /// POST: /Booking/ValidateCoupon
        /// Validates a coupon code and returns discount information
        /// </summary>
        [HttpPost]
        public IActionResult ValidateCoupon([FromBody] ValidateCouponModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Code))
                {
                    return Json(new { success = false, message = "Please provide a coupon code." });
                }

                // Fixed: Changed 'code' to 'model.Code'
                var coupon = _unitOfWork.Coupon.Get(c => c.Code == model.Code && c.IsActive == true, tracked: false);
                if (coupon == null)
                {
                    return Json(new { success = false, message = "Invalid coupon code." });
                }

                // Check if coupon is expired
                if (coupon.ExpiryDate.HasValue && coupon.ExpiryDate.Value < DateTime.Today)
                {
                    return Json(new { success = false, message = "This coupon has expired." });
                }

                // Check stay window
                if (coupon.StartDate.HasValue && model.BookingDate.HasValue
                    && model.BookingDate.Value.Date < coupon.StartDate.Value.Date)
                {
                    return Json(new { success = false, message = $"This coupon is valid for stays from {coupon.StartDate.Value:d} onwards." });
                }
                if (coupon.EndDate.HasValue && model.BookingDate.HasValue
                    && model.BookingDate.Value.Date > coupon.EndDate.Value.Date)
                {
                    return Json(new { success = false, message = $"This coupon is valid for stays until {coupon.EndDate.Value:d} only." });
                }

                // Check usage limit
                if (coupon.UsageLimit.HasValue)
                {
                    var usageCount = _unitOfWork.Booking.Count(b =>
                        b.CouponCode == coupon.Code &&
                        b.Status != BookingStatus.Cancelled);
                    if (usageCount >= coupon.UsageLimit.Value)
                    {
                        return Json(new { success = false, message = "This coupon has reached its usage limit." });
                    }
                }

                // Fixed: Changed to use model properties
                decimal subtotal = model.ChaletPrice + model.DinnerPrice;

                // Check minimum amount requirement
                if (subtotal < coupon.MinAmount)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"This coupon requires a minimum purchase of {coupon.MinAmount:C2}."
                    });
                }

                // Calculate discount amount
                decimal discountAmount = 0;
                if (coupon.Type == CouponType.Percentage)
                {
                    // Fixed: Use model.ChaletPrice instead of undefined chaletPrice
                    discountAmount = (model.ChaletPrice * coupon.Value) / 100;
                    discountAmount = Math.Min(discountAmount, model.ChaletPrice);
                }
                else // Fixed amount
                {
                    discountAmount = Math.Min(coupon.Value, model.ChaletPrice);
                }

                return Json(new
                {
                    success = true,
                    coupon = new
                    {
                        code = coupon.Code,
                        type = coupon.Type.ToString(),
                        value = coupon.Value,
                        description = coupon.Description ?? GetDefaultDescription(coupon),
                        discountAmount = discountAmount
                    }
                });
            }
            catch (Exception ex)
            {
                // Fixed: Use model.Code instead of undefined code variable
                _logger.LogError(ex, "Error validating coupon code {Code}", model.Code);
                return Json(new { success = false, message = "An error occurred while validating the coupon." });
            }
        }

        private string GetDefaultDescription(Coupon coupon)
        {
            return coupon.Type == CouponType.Percentage
                ? $"{coupon.Value}% Off"
                : $"OMR {coupon.Value:F2} Off";
        }

        /// <summary>
        /// Helper method to repopulate ViewModel collections (ChaletList, DinnerOptions) when returning to the view.
        /// </summary>
        private void PopulateViewModelCollections(BookingVM model)
        {
            var isArabic = CultureInfo.CurrentCulture.TwoLetterISOLanguageName == "ar";

            // Handle chalet selection
            if (model.Chalet?.Id > 0)
            {
                var chalet = _unitOfWork.Chalet.Get(c => c.Id == model.Chalet.Id);
                model.Chalet = chalet ?? model.Chalet;
                model.PreselectedChaletName = isArabic ? chalet?.NameAr : chalet?.Name;
            }
            else
            {
                var chalets = _unitOfWork.Chalet.GetAll();
                model.ChaletList = chalets.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = isArabic ? c.NameAr : c.Name
                }).ToList();
            }

            // Handle dinner options
            var existingPlateCounts = (model.DinnerOptions ?? new List<DinnerOption>())
                .ToDictionary(d => d.Id, d => d.PlateCount);
            var dinnerOptions = _unitOfWork.DinnerOption.GetAll() ?? Enumerable.Empty<DinnerOption>();
            model.DinnerOptions = dinnerOptions.Select(d => new DinnerOption
            {
                Id = d.Id,
                Name = d.Name,
                NameAr = d.NameAr,
                Description = d.Description,
                DescriptionAr = d.DescriptionAr,
                Price = d.Price,
                ImageUrl = d.ImageUrl,
                PlateCount = existingPlateCounts.ContainsKey(d.Id) ? existingPlateCounts[d.Id] : 0
            }).ToList();

            if (model.MealSelection != null)
            {
                // Populate available breakfasts
                model.MealSelection.AvailableBreakfasts = _unitOfWork.MealType
                    .GetAll(m => m.MealCategory.ToLower() == "breakfast" && m.IsActive)
                    .Select(m => new MealTypeViewModel
                    {
                        Id = m.Id,
                        Name = m.Name,
                        NameAr = m.NameAr,
                        Description = m.Description,
                        DescriptionAr = m.DescriptionAr,
                        Price = m.Price,
                        ImageUrl = m.ImageUrl,
                        MealCategory = m.MealCategory.ToLower(),
                        Source = m.Source,
                        ServingSize = m.ServingSize,
                        ExpensePerUnit = m.ExpensePerUnit,
                        IsActive = m.IsActive
                    }).ToList();

                // Populate available dinners
                model.MealSelection.AvailableDinners = _unitOfWork.MealType
                    .GetAll(m => m.MealCategory.ToLower() == "dinner" && m.IsActive)
                    .Select(m => new MealTypeViewModel
                    {
                        Id = m.Id,
                        Name = m.Name,
                        NameAr = m.NameAr,
                        Description = m.Description,
                        DescriptionAr = m.DescriptionAr,
                        Price = m.Price,
                        ImageUrl = m.ImageUrl,
                        MealCategory = m.MealCategory.ToLower(),
                        DinnerType = m.DinnerType,
                        Source = m.Source,
                        ServingSize = m.ServingSize,
                        ExpensePerUnit = m.ExpensePerUnit,
                        IsActive = m.IsActive
                    }).ToList();

                // Populate available addons
                model.MealSelection.AvailableAddOns = _unitOfWork.AddOn
                    .GetAll(a => a.IsActive)
                    .Select(a => new AddOnViewModel
                    {
                        Id = a.Id,
                        Name = a.Name,
                        NameAr = a.NameAr,
                        Price = a.Price,
                        ImageUrl = a.ImageUrl,
                        Source = a.Source,
                        Quantity = 1,
                        ExpensePerUnit = a.ExpensePerUnit,
                        IsActive = a.IsActive
                    }).ToList();
            }

            // Set party coordinator
            var partyCoordinator = _unitOfWork.PartyCoordinator.GetAll(tracked: false).FirstOrDefault();
            model.PartyCoordinator = partyCoordinator;

            // Preserve or fetch coupon information
            if (!string.IsNullOrEmpty(model.Booking?.CouponCode) && model.AppliedCoupon == null)
            {
                var coupon = _unitOfWork.Coupon.Get(c => c.Code == model.Booking.CouponCode);
                if (coupon != null
                    && (!coupon.ExpiryDate.HasValue || coupon.ExpiryDate.Value >= DateTime.Today)
                    && (!coupon.StartDate.HasValue || model.Booking.CheckInDate.Date >= coupon.StartDate.Value.Date)
                    && (!coupon.EndDate.HasValue || model.Booking.CheckInDate.Date <= coupon.EndDate.Value.Date))
                {
                    model.CouponCode = coupon.Code;
                    model.AppliedCoupon = coupon;
                }
            }
        }

        /// <summary>
        /// GET: /Booking/CheckAvailability
        /// Called via AJAX to check if a chalet is available for the selected dates.
        /// </summary>
        [HttpGet]
        public IActionResult CheckAvailability(int chaletId, DateTime checkIn, DateTime checkOut)
        {
            var chalet = _unitOfWork.Chalet.Get(c => c.Id == chaletId, tracked: false);
            if (chalet == null) return Json(new { available = false });

            var proposed = new Booking { BookingMode = BookingMode.FullDay, CheckInDate = checkIn, CheckOutDate = checkOut };
            var candidates = _unitOfWork.Booking.GetAll(b =>
                b.ChaletId == chaletId &&
                b.Status != BookingStatus.Cancelled)
                .ToList();

            bool available = !HasTimeConflict(proposed, candidates, chalet);
            return Json(new { available });
        }

        /// <summary>
        /// GET: /Booking/GetChaletCalendar
        /// Returns JSON data for FullCalendar for a specific chalet,
        /// including both booked/pending events and "Available" days.
        /// </summary>
        [HttpGet]
        public IActionResult GetChaletCalendar(int chaletId, DateTime? start, DateTime? end)
        {
            DateTime startDate = start ?? DateTime.Today;
            DateTime endDate = end ?? DateTime.Today.AddMonths(3);
            bool isArabic = CultureInfo.CurrentUICulture.Name.StartsWith("ar");

            // Get all active bookings in the specified range.
            var bookings = _unitOfWork.Booking.GetAll(b =>
                b.ChaletId == chaletId &&
                b.Status != BookingStatus.Cancelled &&
                b.CheckOutDate >= startDate &&
                b.CheckInDate <= endDate,
                tracked: false
            );

            var events = new List<object>();

            // Add booking events.
            foreach (var b in bookings)
            {
                bool isConfirmed = b.Status == BookingStatus.Confirmed;
                string statusText = isConfirmed ? (isArabic ? "محجوز" : "Booked") : (isArabic ? "محجوز" : "Booked");
                string color = isConfirmed ? "#ff0000" : "#ffa500"; // Keep pending color

                events.Add(new
                {
                    id = b.Id,
                    title = statusText,
                    start = b.CheckInDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                    end = b.CheckOutDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                    color = color
                });
            }

            // Add "Available" events for days with no bookings.
            for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
            {
                bool isBooked = bookings.Any(b => date >= b.CheckInDate.Date && date < b.CheckOutDate.Date);
                if (!isBooked)
                {
                    events.Add(new
                    {
                        id = $"available-{date:yyyyMMdd}",
                        title = isArabic ? "متاح" : "Available",
                        start = date.ToString("yyyy-MM-ddTHH:mm:ss"),
                        end = date.AddDays(1).ToString("yyyy-MM-ddTHH:mm:ss"),
                        color = "#00ff00"
                    });
                }
            }

            return Json(events);
        }

        /// <summary>
        /// GET: /Booking/GetAllChaletsCalendar
        /// Returns calendar data for all chalets (useful for a global availability view).
        /// </summary>
        [HttpGet]
        public IActionResult GetAllChaletsCalendar(DateTime? start, DateTime? end)
        {
            DateTime startDate = start ?? DateTime.Today;
            DateTime endDate = end ?? DateTime.Today.AddMonths(1);
            bool isArabic = CultureInfo.CurrentUICulture.Name.StartsWith("ar");
            DateTime today = DateTime.Today;

            var chalets = _unitOfWork.Chalet.GetAll(tracked: false);
            var bookings = _unitOfWork.Booking.GetAll(b =>
                b.Status != BookingStatus.Cancelled &&
                b.CheckOutDate >= startDate &&
                b.CheckInDate <= endDate,
                includeProperties: "Chalet",
                tracked: false
            );

            var events = new List<object>();

            // Add availability events for each chalet
            foreach (var chalet in chalets)
            {
                for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
                {
                    // For PAST dates: always show as unavailable (hides real status)
                    if (date < today)
                    {
                        events.Add(new
                        {
                            id = $"past-{chalet.Id}-{date:yyyyMMdd}",
                            title = $"{(isArabic ? chalet.NameAr : chalet.Name)} - {(isArabic ? "غير متاح" : "Unavailable")}",
                            start = date.ToString("yyyy-MM-ddTHH:mm:ss"),
                            end = date.AddDays(1).ToString("yyyy-MM-ddTHH:mm:ss"),
                            color = "#9ca3af", // Gray
                            extendedProps = new
                            {
                                chaletId = chalet.Id,
                                chaletName = isArabic ? chalet.NameAr : chalet.Name,
                                status = "past"
                            }
                        });
                    }
                    // For CURRENT/FUTURE dates: show real status
                    else
                    {
                        bool isBooked = bookings.Any(b =>
                            b.ChaletId == chalet.Id &&
                            date >= b.CheckInDate.Date &&
                            date < b.CheckOutDate.Date
                        );

                        if (isBooked)
                        {
                            var booking = bookings.First(b =>
                                b.ChaletId == chalet.Id &&
                                date >= b.CheckInDate.Date &&
                                date < b.CheckOutDate.Date
                            );

                            events.Add(new
                            {
                                id = $"booking-{booking.Id}-{date:yyyyMMdd}",
                                title = $"{(isArabic ? chalet.NameAr : chalet.Name)} - {(booking.Status == BookingStatus.Confirmed ? (isArabic ? "محجوز" : "Booked") : (isArabic ? "قيد الانتظار" : "Pending"))}",
                                start = date.ToString("yyyy-MM-ddTHH:mm:ss"),
                                end = date.AddDays(1).ToString("yyyy-MM-ddTHH:mm:ss"),
                                color = booking.Status == BookingStatus.Confirmed ? "#ef4444" : "#f59e0b",
                                extendedProps = new
                                {
                                    chaletId = chalet.Id,
                                    chaletName = isArabic ? chalet.NameAr : chalet.Name,
                                    status = booking.Status == BookingStatus.Confirmed ? "booked" : "pending"
                                }
                            });
                        }
                        else
                        {
                            events.Add(new
                            {
                                id = $"available-{chalet.Id}-{date:yyyyMMdd}",
                                title = $"{(isArabic ? chalet.NameAr : chalet.Name)} - {(isArabic ? "متاح" : "Available")}",
                                start = date.ToString("yyyy-MM-ddTHH:mm:ss"),
                                end = date.AddDays(1).ToString("yyyy-MM-ddTHH:mm:ss"),
                                color = "#10b981",
                                extendedProps = new
                                {
                                    chaletId = chalet.Id,
                                    chaletName = isArabic ? chalet.NameAr : chalet.Name,
                                    status = "available"
                                }
                            });
                        }
                    }
                }
            }

            return Json(events);
        }

        /// <summary>
        /// GET: /Booking/BookingConfirmation
        /// Displays a simple confirmation view after a successful booking.
        /// </summary>
        [HttpGet]
        public IActionResult BookingConfirmation(int id, string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized();
            }

            // Debug: Check if booking exists with this ID at all
            var bookingById = _unitOfWork.Booking.Get(b => b.Id == id);
            var bookingWithToken = _unitOfWork.Booking.Get(b => b.Id == id && b.ConfirmationToken == token, includeProperties: "Chalet");

            // Add debug info
            TempData["debug"] = $"BookingId: {id}, Token: {token}, BookingExists: {bookingById != null}, " +
                               $"TokenMatch: {bookingWithToken != null}, " +
                               $"CurrentToken: {bookingById?.ConfirmationToken}, " +
                               $"Status: {bookingById?.Status}";

            if (bookingWithToken == null)
            {
                // Don't return NotFound yet, redirect to home with debug info
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على تأكيد الحجز." : "Booking confirmation not found.";
                return RedirectToAction("Index", "Home", new {area = ""});
            }

            var vm = BuildBookingVmFromDb(bookingWithToken);
            return View(vm);
        }

        /// <summary>
        /// POST: /Booking/ProcessPayment
        /// Initiates the payment process by creating a session and redirecting to their payment page
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayment(int id, string token, PaymentMethod paymentMethod, bool payInitialOnly = false)
        {
            try
            {
                // Get booking directly from DB using token
                var booking = _unitOfWork.Booking.Get(b => b.Id == id && b.ReviewToken == token);

                if (booking == null)
                {
                    _logger.LogError("Booking not found or invalid token during payment processing. ID: {Id}, Token: {Token}", id, token);
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "الحجز غير صالح أو منتهي الصلاحية. يرجى المحاولة مرة أخرى." : "Invalid or expired booking. Please try again.";
                    return RedirectToAction("Index", "Home", new {area = ""});
                }

                // Ensure booking is in pending state and not expired
                if (booking.Status != BookingStatus.Pending || booking.PendingExpiresAt < DateTime.UtcNow)
                {
                    _logger.LogWarning("Attempted to process expired or non-pending booking. ID: {Id}, Status: {Status}", booking.Id, booking.Status);
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "انتهت صلاحية هذا الحجز أو لم يعد معلقاً. يرجى إنشاء حجز جديد." : "This booking has expired or is no longer pending. Please create a new booking.";
                    return RedirectToAction("CreateBooking", new { area = "" });
                }

                var siteConfig = await _siteConfigService.GetConfigurationAsync();

                // --- Payment bypass (dev/testing override) ---
                if (siteConfig.IsPaymentBypassEnabled)
                {
                    booking.Status = BookingStatus.Confirmed;
                    booking.PaymentDate = DateTime.UtcNow;
                    booking.TotalPaid += booking.TotalPrice;
                    booking.IsPartialPayment = false;
                    booking.InitialPaymentAmount = booking.TotalPrice;
                    booking.RemainingBalance = 0;
                    booking.ConfirmationToken = Guid.NewGuid().ToString("N");

                    // Move ID image from temp if needed
                    MoveIdImageFromTemp(booking);

                    _unitOfWork.Booking.Update(booking);
                    _unitOfWork.Save();

                    // Send notifications
                    var vm = CreateBookingVMForNotifications(booking.Id);
                    if (siteConfig.IsWhatsAppEnabled)
                    {
                        var guestMessage = await _whatsAppTemplateService.RenderBilingualAsync("BookingConfirmation", BuildBookingPlaceholders(vm));
                        _messageQueue.EnqueueWhatsApp(booking.GuestPhone, guestMessage);

                        bool hasMeals = (vm.MealSelection?.DailySelections?.Any(d =>
                            d.SelectedBreakfastId.HasValue ||
                            d.SelectedDinnerId.HasValue ||
                            (d.SelectedAddOns?.Any(a => a.Quantity > 0) ?? false)) ?? false) ||
                            (vm.DinnerOptions?.Any(d => d.PlateCount > 0) ?? false);
                        if (hasMeals)
                        {
                            var contactInfo = _unitOfWork.ContactInfo.GetAll().FirstOrDefault();
                            if (contactInfo?.ChefPhone != null)
                            {
                                var chefMessage = await _whatsAppTemplateService.RenderBilingualAsync("ChefNotification", BuildBookingPlaceholders(vm));
                                _messageQueue.EnqueueWhatsApp(contactInfo.ChefPhone, chefMessage);
                            }
                        }

                        var adminPlaceholders = BuildBookingPlaceholders(vm);
                        adminPlaceholders["ActionTypeAr"] = "إنشاء";
                        adminPlaceholders["ActionTypeEn"] = "Created";
                        var adminMessage = await _whatsAppTemplateService.RenderBilingualAsync("AdminNotification", adminPlaceholders);
                        var admins = await _userManager.Users.Where(u => !string.IsNullOrEmpty(u.PhoneNumber)).ToListAsync();
                        foreach (var admin in admins)
                            _messageQueue.EnqueueWhatsApp(admin.PhoneNumber, adminMessage);
                    }

                    if (siteConfig.IsSmsEnabled)
                    {
                        var gateCommandService = new WebUtilities.GateCommandService(_unitOfWork);
                        var gateCommand = gateCommandService.GenerateGateCommand(
                            vm.Booking.GuestPhone,
                            vm.Booking.CheckInDate,
                            vm.Booking.CheckOutDate,
                            vm.Chalet.Id
                        );
                        await _smsalaSmsService.SendSmsCommandAsync(vm.Chalet.GateSimNumber, gateCommand);
                    }

                    _logger.LogInformation("Payment bypassed for booking {BookingId}", booking.Id);
                    return Redirect($"/Booking/BookingConfirmation?id={booking.Id}&token={booking.ConfirmationToken}");
                }

                // --- Validate submitted payment method is actually enabled ---
                bool methodEnabled = paymentMethod switch
                {
                    PaymentMethod.OnlineGateway  => siteConfig.IsOnlinePaymentEnabled,
                    PaymentMethod.CashOnArrival  => siteConfig.IsCashOnArrivalEnabled,
                    PaymentMethod.ManualTransfer => siteConfig.IsManualTransferEnabled,
                    _ => false
                };
                if (!methodEnabled)
                {
                    _logger.LogWarning("Guest submitted disabled payment method {Method} for booking {BookingId}", paymentMethod, booking.Id);
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "طريقة الدفع المختارة غير متاحة. يرجى اختيار طريقة أخرى." : "The selected payment method is not available. Please choose another.";
                    return RedirectToAction("BookingReview", new { id, token, area = "" });
                }

                // --- Cash on Arrival ---
                if (paymentMethod == PaymentMethod.CashOnArrival)
                {
                    booking.PaymentMethod = PaymentMethod.CashOnArrival;
                    booking.Status = BookingStatus.Confirmed;
                    booking.TotalPaid = 0;
                    booking.IsPartialPayment = false;
                    booking.InitialPaymentAmount = booking.TotalPrice;
                    booking.RemainingBalance = 0;
                    booking.PaymentDate = DateTime.UtcNow;
                    booking.ConfirmationToken = Guid.NewGuid().ToString("N");

                    // Move ID image from temp
                    MoveIdImageFromTemp(booking);

                    _unitOfWork.Booking.Update(booking);
                    _unitOfWork.Save();

                    var cashVm = CreateBookingVMForNotifications(booking.Id);
                    if (siteConfig.IsWhatsAppEnabled)
                    {
                        var guestMsg = await _whatsAppTemplateService.RenderBilingualAsync("CashBookingConfirmation", BuildBookingPlaceholders(cashVm));
                        _messageQueue.EnqueueWhatsApp(booking.GuestPhone, guestMsg);

                        var adminPlaceholders = BuildBookingPlaceholders(cashVm);
                        adminPlaceholders["ActionTypeAr"] = "إنشاء (نقدي)";
                        adminPlaceholders["ActionTypeEn"] = "Created (Cash)";
                        var adminMsg = await _whatsAppTemplateService.RenderBilingualAsync("AdminNotification", adminPlaceholders);
                        var admins = await _userManager.Users.Where(u => !string.IsNullOrEmpty(u.PhoneNumber)).ToListAsync();
                        foreach (var admin in admins) _messageQueue.EnqueueWhatsApp(admin.PhoneNumber, adminMsg);
                    }
                    if (siteConfig.IsSmsEnabled && cashVm.Chalet?.GateSimNumber != null)
                    {
                        var gateCommandService = new WebUtilities.GateCommandService(_unitOfWork);
                        var gateCommand = gateCommandService.GenerateGateCommand(booking.GuestPhone, booking.CheckInDate, booking.CheckOutDate, cashVm.Chalet.Id);
                        await _smsalaSmsService.SendSmsCommandAsync(cashVm.Chalet.GateSimNumber, gateCommand);
                    }
                    _logger.LogInformation("Cash on arrival booking confirmed: {BookingId}", booking.Id);
                    return Redirect($"/Booking/BookingConfirmation?id={booking.Id}&token={booking.ConfirmationToken}");
                }

                // --- Manual Transfer ---
                if (paymentMethod == PaymentMethod.ManualTransfer)
                {
                    booking.PaymentMethod = PaymentMethod.ManualTransfer;
                    booking.PendingExpiresAt = DateTime.UtcNow.AddHours(24);

                    // Set partial/full payment fields
                    if (payInitialOnly && siteConfig.IsInitialPaymentEnabled)
                    {
                        decimal initialAmt = CalculateInitialPaymentAmount(booking.TotalPrice, booking.SecurityDepositAmount, siteConfig);
                        booking.IsPartialPayment = true;
                        booking.InitialPaymentAmount = initialAmt;
                        booking.RemainingBalance = booking.TotalPrice - initialAmt;
                    }
                    else
                    {
                        booking.IsPartialPayment = false;
                        booking.InitialPaymentAmount = booking.TotalPrice;
                        booking.RemainingBalance = 0;
                    }

                    // Move ID image from temp now (so it's safe even if user takes a while)
                    MoveIdImageFromTemp(booking);

                    _unitOfWork.Booking.Update(booking);
                    _unitOfWork.Save();

                    _logger.LogInformation("Manual transfer initiated for booking {BookingId}", booking.Id);
                    return RedirectToAction("ManualPayment", new { id = booking.Id, token = booking.ReviewToken, area = "" });
                }

                // --- Online Gateway (SIPG) ---
                // Determine charge amount (initial or full)
                decimal chargeAmount;
                if (payInitialOnly && siteConfig.IsInitialPaymentEnabled)
                {
                    chargeAmount = CalculateInitialPaymentAmount(booking.TotalPrice, booking.SecurityDepositAmount, siteConfig);
                    booking.IsPartialPayment = true;
                    booking.InitialPaymentAmount = chargeAmount;
                    booking.RemainingBalance = booking.TotalPrice - chargeAmount;
                }
                else
                {
                    chargeAmount = booking.TotalPrice;
                    booking.IsPartialPayment = false;
                    booking.InitialPaymentAmount = booking.TotalPrice;
                    booking.RemainingBalance = 0;
                }

                // Create redirect URLs
                string successUrl = Url.Action("PaymentSuccess", "Booking",
                    new { area= "", id = booking.Id, token = booking.ReviewToken }, Request.Scheme);
                string cancelUrl = Url.Action("PaymentCancel", "Booking",
                    new { area = "", id = booking.Id, token = booking.ReviewToken }, Request.Scheme);

                // Call SIPG service to prepare encrypted request
                var response = await _sipgService.CreatePaymentRequestAsync(
                    booking.Id,
                    chargeAmount,
                    booking.GuestName,
                    successUrl,
                    cancelUrl
                );

                if (!response.Success || string.IsNullOrWhiteSpace(response.EncryptedRequest))
                {
                    _logger.LogError("Failed to create SIPG payment request for Booking ID: {BookingId}", booking.Id);
                    TempData["error"] = response.ErrorMessage ?? "Unable to process payment. Please try again.";
                    return RedirectToAction("BookingReview", new { id, token, area = "" });
                }

                // Save payment record
                var payment = new Payment
                {
                    BookingId = booking.Id,
                    SipgOrderId = response.OrderId,
                    PaymentStatus = "Initiated",
                    Amount = chargeAmount,
                    CreatedAt = DateTime.UtcNow,
                    ReviewToken = booking.ReviewToken
                };
                _unitOfWork.Payment.Add(payment);

                // Update booking status
                booking.Status = BookingStatus.PaymentProcessing;
                _unitOfWork.Booking.Update(booking);
                _unitOfWork.Save();

                _logger.LogInformation("Redirecting to SIPG for booking {BookingId}, Order ID: {OrderId}", booking.Id, response.OrderId);

                // Return auto-post form for SIPG Bank Hosted redirection
                var htmlForm = $@"
<!DOCTYPE html>
<html>
<head>
    <title>Redirecting to Payment...</title>
    <style>
        body {{ font-family: Arial, sans-serif; text-align: center; padding: 50px; }}
        .loader {{ border: 4px solid #f3f3f3; border-top: 4px solid #3498db; border-radius: 50%; width: 50px; height: 50px; animation: spin 1s linear infinite; margin: 20px auto; }}
        @keyframes spin {{ 0% {{ transform: rotate(0deg); }} 100% {{ transform: rotate(360deg); }} }}
    </style>
</head>
<body>
    <h3>Redirecting to Payment Gateway...</h3>
    <div class='loader'></div>
    <p>Please wait while we redirect you to the payment page.</p>

    <form id='sipgForm' action='{_sipgService.GetPaymentUrl()}' method='POST'>
        <input type='hidden' name='access_code' value='{_sipgService.AccessCode}' />
        <input type='hidden' name='encRequest' value='{response.EncryptedRequest}' />
        <noscript>
            <button type='submit'>Click here if you are not redirected automatically</button>
        </noscript>
    </form>

    <script>
        document.getElementById('sipgForm').submit();
    </script>
</body>
</html>";

                return Content(htmlForm, "text/html");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error during payment initiation");
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "حدث خطأ غير متوقع. يرجى المحاولة مرة أخرى لاحقاً." : "An unexpected error occurred. Please try again later.";
                return RedirectToAction("BookingReview", new { id, token, area = "" });
            }
        }

        /// <summary>
        /// POST: /Booking/PaymentSuccess
        /// Handles successful payments by verifying the session status with SIPG
        /// </summary>
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> PaymentSuccess()
        {
            try
            {
                // Use the correct parameter names that SIPG actually sends
                string order_id = Request.Form["orderNo"].FirstOrDefault();           
                string encResponse = Request.Form["encResp"].FirstOrDefault();       

                if (string.IsNullOrEmpty(order_id) || string.IsNullOrEmpty(encResponse))
                {
                    // Enhanced error message with all available data
                    _logger.LogWarning("Missing required payment parameters for order {OrderId}", order_id);
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم استلام استجابة دفع غير صالحة. يرجى التواصل مع الدعم." : "Invalid payment response received. Please contact support.";
                    return RedirectToAction("Index", "Home", new { area = "" });
                }

                // Find payment record
                var payment = _unitOfWork.Payment.Get(p => p.SipgOrderId == order_id);
                if (payment == null)
                {
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على سجل الدفع." : "Payment record not found.";
                    return RedirectToAction("Index", "Home", new { area = "" });
                }

                // Get booking
                var booking = _unitOfWork.Booking.Get(b => b.Id == payment.BookingId);
                if (booking == null)
                {
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على الحجز." : "Booking not found.";
                    return RedirectToAction("Index", "Home", new { area = "" });
                }

                // Process response
                var (success, result, errorMessage) = _sipgService.ProcessPaymentResponse(encResponse);
                if (!success || result == null)
                {
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "فشل التحقق من الدفع. يرجى التواصل مع الدعم." : "Payment verification failed. Please contact support.";
                    return RedirectToAction("BookingReview", new { id = booking.Id, token = booking.ReviewToken, area = "" });
                }

                // Update payment record
                payment.PaymentStatus = result.OrderStatus;
                payment.UpdatedAt = DateTime.UtcNow;
                payment.SipgTrackingId = result.TrackingId;
                payment.BankRefNo = result.BankRefNo;
                payment.PaymentMode = result.PaymentMode;
                payment.CardName = result.CardName;
                payment.StatusCode = result.StatusCode;
                payment.StatusMessage = result.StatusMessage;
                payment.FailureMessage = result.FailureMessage;
                payment.TransactionDate = DateTime.TryParse(result.TransactionDate, out var tDate) ? tDate : null;
                payment.OrderDateTime = DateTime.TryParse(result.OrderDateTime, out var oDate) ? oDate : null;

                if (_sipgService.IsPaymentSuccessful(result.OrderStatus))
                {
                    // ✅ Mark as paid
                    booking.Status = BookingStatus.Confirmed;
                    booking.PaymentDate = DateTime.UtcNow;
                    booking.TotalPaid += payment.Amount;

                    // ✅ Move ID image if still in /temp/
                    MoveIdImageFromTemp(booking);

                    // ✅ Compose BookingVM for notifications
                    var vm = CreateBookingVMForNotifications(booking.Id);
                    var featureConfig = await _siteConfigService.GetConfigurationAsync();

                    // ✅ Send WhatsApp messages
                    if (featureConfig.IsWhatsAppEnabled)
                    {
                        var guestMessage = await _whatsAppTemplateService.RenderBilingualAsync("BookingConfirmation", BuildBookingPlaceholders(vm));
                        _messageQueue.EnqueueWhatsApp(booking.GuestPhone, guestMessage);

                        // Send chef notification only if meals were selected
                        bool hasMeals = (vm.MealSelection?.DailySelections?.Any(d =>
                            d.SelectedBreakfastId.HasValue ||
                            d.SelectedDinnerId.HasValue ||
                            (d.SelectedAddOns?.Any(a => a.Quantity > 0) ?? false)) ?? false) ||
                            (vm.DinnerOptions?.Any(d => d.PlateCount > 0) ?? false);
                        if (hasMeals)
                        {
                            var contactInfo = _unitOfWork.ContactInfo.GetAll().FirstOrDefault();
                            if (contactInfo?.ChefPhone != null)
                            {
                                var chefMessage = await _whatsAppTemplateService.RenderBilingualAsync("ChefNotification", BuildBookingPlaceholders(vm));
                                _messageQueue.EnqueueWhatsApp(contactInfo.ChefPhone, chefMessage);
                            }
                        }

                        var adminPlaceholders1 = BuildBookingPlaceholders(vm);
                        adminPlaceholders1["ActionTypeAr"] = "إنشاء";
                        adminPlaceholders1["ActionTypeEn"] = "Created";
                        var adminMessage = await _whatsAppTemplateService.RenderBilingualAsync("AdminNotification", adminPlaceholders1);
                        var admins = await _userManager.Users.Where(u => !string.IsNullOrEmpty(u.PhoneNumber)).ToListAsync();
                        foreach (var admin in admins)
                        {
                            _messageQueue.EnqueueWhatsApp(admin.PhoneNumber, adminMessage);
                        }
                    }

                    // gate sms code
                    if (featureConfig.IsSmsEnabled)
                    {
                        var gateCommandService = new WebUtilities.GateCommandService(_unitOfWork);
                        var gateCommand = gateCommandService.GenerateGateCommand(
                            vm.Booking.GuestPhone,
                            vm.Booking.CheckInDate,
                            vm.Booking.CheckOutDate,
                            vm.Chalet.Id
                        );
                        await _smsalaSmsService.SendSmsCommandAsync(vm.Chalet.GateSimNumber, gateCommand);
                    }

                    TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تمت عملية الدفع بنجاح!" : "Payment completed successfully!";
                }
                else
                {
                    // ❌ Failed or Aborted
                    booking.Status = BookingStatus.PaymentFailed;
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? $"فشل الدفع: {result.FailureMessage ?? result.StatusMessage}" : $"Payment failed: {result.FailureMessage ?? result.StatusMessage}";
                    return RedirectToAction("Index", "Home", new { area = "" });
                }

                booking.ConfirmationToken = Guid.NewGuid().ToString("N");
                _unitOfWork.Payment.Update(payment);
                _unitOfWork.Booking.Update(booking);
                _unitOfWork.Save();

                return Redirect($"/Booking/BookingConfirmation?id={booking.Id}&token={booking.ConfirmationToken}");
            }
            catch (Exception ex)
            {
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? $"حدث خطأ غير متوقع أثناء معالجة دفعتك. يرجى التواصل مع الدعم. الخطأ: {ex.Message}" : $"An unexpected error occurred while processing your payment. Please contact support. Error: {ex.Message}";
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

        /// <summary>
        /// POST: /Booking/PaymentCancel
        /// Handles cancelled payments
        /// </summary>
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public IActionResult PaymentCancel()
        {
            try
            {
                // Use the correct parameter names that SIPG actually sends
                string order_id = Request.Form["orderNo"].FirstOrDefault();
                string encResponse = Request.Form["encResp"].FirstOrDefault();

                if (string.IsNullOrEmpty(order_id) || string.IsNullOrEmpty(encResponse))
                {
                    _logger.LogWarning("Missing required payment parameters for order {OrderId}", order_id);
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم استلام استجابة دفع غير صالحة. يرجى التواصل مع الدعم." : "Invalid payment response received. Please contact support.";
                    return RedirectToAction("Index", "Home", new { area = "" });
                }

                // Retrieve payment using SIPG Order ID
                var payment = _unitOfWork.Payment.Get(p => p.SipgOrderId == order_id);
                if (payment == null)
                {
                    _logger.LogError("Payment record not found for cancelled SIPG order: {OrderId}", order_id);
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على سجل الدفع." : "Payment record not found.";
                    return RedirectToAction("Index", "Home", new { area = "" });
                }

                // Retrieve booking
                var booking = _unitOfWork.Booking.Get(b => b.Id == payment.BookingId);
                if (booking == null)
                {
                    _logger.LogError("Booking not found for cancelled payment. Booking ID: {BookingId}", payment.BookingId);
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على الحجز." : "Booking not found.";
                    return RedirectToAction("Index", "Home", new { area = "" });
                }

                // Process cancellation response for better error handling
                string errorMessage;
                if (!string.IsNullOrEmpty(encResponse))
                {
                    var (success, result, errorMsg) = _sipgService.ProcessPaymentResponse(encResponse);
                    if (success && result != null)
                    {
                        payment.PaymentStatus = result.OrderStatus;
                        payment.StatusCode = result.StatusCode;
                        payment.StatusMessage = result.StatusMessage;
                        payment.FailureMessage = result.FailureMessage;
                        payment.UpdatedAt = DateTime.UtcNow;

                        // More specific error message based on the result
                        bool isAr = CultureInfo.CurrentCulture.Name.StartsWith("ar");
                        errorMessage = !string.IsNullOrEmpty(result.FailureMessage)
                            ? (isAr ? $"تم إلغاء الدفع: {result.FailureMessage}" : $"Payment was cancelled: {result.FailureMessage}")
                            : (isAr ? "تم إلغاء دفعتك. يمكنك المحاولة مرة أخرى أو تعديل حجزك." : "Your payment was cancelled. You can try again or modify your booking.");
                    }
                    else
                    {
                        payment.PaymentStatus = "Aborted";
                        payment.UpdatedAt = DateTime.UtcNow;
                        errorMessage = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم إلغاء الدفع. يمكنك المحاولة مرة أخرى أو تعديل حجزك." : "Payment was cancelled. You can try again or modify your booking.";
                    }
                }
                else
                {
                    payment.PaymentStatus = "Aborted";
                    payment.UpdatedAt = DateTime.UtcNow;
                    errorMessage = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم إلغاء الدفع. يمكنك المحاولة مرة أخرى أو تعديل حجزك." : "Payment was cancelled by user. You can try again or modify your booking.";
                }

                // Roll back booking status to cancelled so if mood changed and they wanted to book it again the time slot will be free
                booking.Status = BookingStatus.Cancelled;

                _unitOfWork.Payment.Update(payment);
                _unitOfWork.Booking.Update(booking);
                _unitOfWork.Save();

                // Rebuild BookingVM for UI preservation
                var chalet = _unitOfWork.Chalet.Get(c => c.Id == booking.ChaletId);
                var bookingVM = new BookingVM
                {
                    Booking = booking,
                    Chalet = chalet
                };
                // TempData["BookingVM"] = JsonConvert.SerializeObject(bookingVM);

                TempData["error"] = errorMessage;

                _logger.LogInformation("Payment cancelled for booking {BookingId}, SIPG Order: {OrderId}", booking.Id, order_id);

                return RedirectToAction("BookingReview", new { id = booking.Id, token = booking.ReviewToken, area = "" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during SIPG payment cancellation");
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "حدث خطأ أثناء معالجة إلغاء الدفع. يرجى المحاولة مرة أخرى." : "An error occurred while processing the payment cancellation. Please try again.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

        /// <summary>
        /// GET: /Booking/InitiatePayment
        /// Admin-only action to manually initiate payment for a booking and send link to guest
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> InitiatePayment(string token)
        {
            try
            {
                // Validate token parameter first
                if (string.IsNullOrWhiteSpace(token))
                {
                    _logger.LogWarning("InitiatePayment called with null or empty token");
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تفاصيل الدفع المقدمة غير صالحة." : "Invalid payment details provided.";
                    return RedirectToAction("Index", "Home", new { area = "" });
                }

                var booking = _unitOfWork.Booking.Get(b => b.ReviewToken == token &&
                                      (b.Status == BookingStatus.PaymentPending ||
                                       b.Status == BookingStatus.PaymentProcessing) &&
                                      b.PaymentTokenExpiresAt > DateTime.UtcNow);

                if (booking == null)
                {
                    _logger.LogWarning("InitiatePayment failed for token {Token}. Possible reasons: not found, wrong status, or expired.", token);
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تعذر معالجة رابط الدفع. قد يكون غير صالحاً أو منتهي الصلاحية." : "Unable to process payment link. It may be invalid or expired.";
                    return RedirectToAction("Index", "Home", new { area = "" });
                }

                string successUrl = Url.Action("PaymentSuccess", "Booking", new { area = "", id = booking.Id, token = booking.ReviewToken }, Request.Scheme);
                string cancelUrl = Url.Action("PaymentCancel", "Booking", new { area = "", id = booking.Id, token = booking.ReviewToken }, Request.Scheme);

                var response = await _sipgService.CreatePaymentRequestAsync(
                    booking.Id,
                    booking.TotalPrice,
                    booking.GuestName,
                    successUrl,
                    cancelUrl
                );

                if (!response.Success || string.IsNullOrEmpty(response.EncryptedRequest))
                {
                    _logger.LogError("Failed to create SIPG payment request for Booking ID: {BookingId}", booking.Id);
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تعذر بدء عملية الدفع. يرجى التواصل مع الدعم." : "Unable to initiate payment. Please contact support.";
                    return RedirectToAction("Index", "Home", new {area = ""});
                }

                // Create payment record
                var payment = new Payment
                {
                    BookingId = booking.Id,
                    SipgOrderId = response.OrderId,
                    PaymentStatus = "Initiated",
                    Amount = booking.TotalPrice,
                    CreatedAt = DateTime.UtcNow,
                    ReviewToken = booking.ReviewToken
                };
                _unitOfWork.Payment.Add(payment);

                booking.Status = BookingStatus.PaymentProcessing;
                _unitOfWork.Booking.Update(booking);
                _unitOfWork.Save();

                _logger.LogInformation("Admin-initiated payment created for Booking ID: {BookingId}, Order ID: {OrderId}", booking.Id, response.OrderId);

                // Return hosted redirect form
                var htmlContent = $@"
<!DOCTYPE html>
<html>
<head>
    <title>Redirecting to Payment...</title>
    <style>
        body {{ font-family: Arial, sans-serif; text-align: center; padding: 50px; }}
        .loader {{ border: 4px solid #f3f3f3; border-top: 4px solid #3498db; border-radius: 50%; width: 50px; height: 50px; animation: spin 1s linear infinite; margin: 20px auto; }}
        @keyframes spin {{ 0% {{ transform: rotate(0deg); }} 100% {{ transform: rotate(360deg); }} }}
    </style>
</head>
<body>
    <h3>Redirecting to Payment Gateway...</h3>
    <div class='loader'></div>
    <p>Please wait while we redirect you to the payment page.</p>

    <form id='sipgForm' action='{_sipgService.GetPaymentUrl()}' method='POST'>
        <input type='hidden' name='access_code' value='{_sipgService.AccessCode}' />
        <input type='hidden' name='encRequest' value='{response.EncryptedRequest}' />
        <noscript>
            <button type='submit'>Click here if you are not redirected automatically</button>
        </noscript>
    </form>

    <script>
        document.getElementById('sipgForm').submit();
    </script>
</body>
</html>";

                return Content(htmlContent, "text/html");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in InitiatePayment for token: {Token}", token);
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "حدث خطأ أثناء بدء عملية الدفع." : "An error occurred while initiating payment.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }
        }

        /// <summary>
        /// GET: /Booking/ProcessAdditionalPayment
        /// Process Additional Payment for modifications to an existing booking
        /// </summary>
        [HttpGet]
        public IActionResult ProcessAdditionalPayment(int paymentId, string token)
        {
            var payment = _unitOfWork.Payment.Get(p => p.Id == paymentId && p.ReviewToken == token);
            if (payment == null || payment.PaymentStatus != "Initiated" || string.IsNullOrEmpty(payment.SipgEncryptedRequest))
            {
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "رابط الدفع غير صالح أو منتهي الصلاحية." : "Invalid or expired payment link.";
                return RedirectToAction("Index", "Home", new {area = ""});
            }

            string html = $@"
<!DOCTYPE html>
<html>
<head>
    <title>Redirecting to Payment...</title>
    <style>
        body {{ font-family: Arial, sans-serif; text-align: center; padding: 50px; }}
        .loader {{ border: 4px solid #f3f3f3; border-top: 4px solid #3498db; border-radius: 50%; width: 50px; height: 50px; animation: spin 1s linear infinite; margin: 20px auto; }}
        @keyframes spin {{ 0% {{ transform: rotate(0deg); }} 100% {{ transform: rotate(360deg); }} }}
    </style>
</head>
<body>
    <h3>Redirecting to Payment Gateway...</h3>
    <div class='loader'></div>
    <p>Please wait while we redirect you to the payment page.</p>

    <form id='sipgForm' action='{_sipgService.GetPaymentUrl()}' method='POST'>
        <input type='hidden' name='access_code' value='{_sipgService.AccessCode}' />
        <input type='hidden' name='encRequest' value='{payment.SipgEncryptedRequest}' />
        <noscript><button type='submit'>Click here if not redirected</button></noscript>
    </form>

    <script>document.getElementById('sipgForm').submit();</script>
</body>
</html>";

            return Content(html, "text/html");
        }

        /// <summary>
        /// POST: /Booking/AdditionalPaymentSuccess
        /// SIPG Additional Payment success callback
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AdditionalPaymentSuccess()
        {
            // Use the correct parameter names that SIPG actually sends
            string order_id = Request.Form["orderNo"].FirstOrDefault();
            string encResponse = Request.Form["encResp"].FirstOrDefault();

            if (string.IsNullOrEmpty(order_id) || string.IsNullOrEmpty(encResponse))
            {
                _logger.LogWarning("Missing required payment parameters for order {OrderId}", order_id);
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم استلام استجابة دفع غير صالحة. يرجى التواصل مع الدعم." : "Invalid payment response received. Please contact support.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            // Find the payment record by SIPG order ID
            var payment = _unitOfWork.Payment.Get(p => p.SipgOrderId == order_id);
            if (payment == null)
            {
                _logger.LogError("Additional payment not found for SIPG order: {OrderId}", order_id);
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على سجل الدفع." : "Payment record not found.";
                return RedirectToAction("Index", "Home", new { area = ""});
            }

            // Process SIPG response
            var (success, result, errorMessage) = _sipgService.ProcessPaymentResponse(encResponse);
            if (!success || result == null)
            {
                _logger.LogError("Failed to process SIPG response for additional payment {OrderId}: {Error}", order_id, errorMessage);
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تعذر التحقق من دفعتك. يرجى التواصل مع الدعم." : "Unable to verify your payment. Please contact support.";
                return RedirectToAction("Index", "Home", new { area = ""});
            }

            // Update payment record
            payment.PaymentStatus = result.OrderStatus;
            payment.UpdatedAt = DateTime.UtcNow;
            payment.SipgTrackingId = result.TrackingId;
            payment.BankRefNo = result.BankRefNo;
            payment.PaymentMode = result.PaymentMode;
            payment.CardName = result.CardName;
            payment.StatusCode = result.StatusCode;
            payment.StatusMessage = result.StatusMessage;
            payment.FailureMessage = result.FailureMessage;
            payment.Currency = result.Currency;
            payment.TransactionDate = DateTime.TryParse(result.TransactionDate, out var transDate) ? transDate : null;
            payment.OrderDateTime = DateTime.TryParse(result.OrderDateTime, out var orderDate) ? orderDate : null;

            _unitOfWork.Payment.Update(payment);

            var booking = _unitOfWork.Booking.Get(b => b.Id == payment.BookingId);
            if (booking == null)
            {
                _logger.LogError("Booking not found for additional payment {PaymentId}", payment.Id);
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على الحجز." : "Booking not found.";
                return RedirectToAction("Index", "Home", new {area = ""});
            }

            if (_sipgService.IsPaymentSuccessful(result.OrderStatus))
            {
                booking.TotalPaid += payment.Amount;
                if (booking.TotalPaid >= booking.TotalPrice)
                {
                    booking.Status = BookingStatus.Confirmed;
                }

                _unitOfWork.Booking.Update(booking);
                _unitOfWork.Save();

                // Send confirmation message to guests only I will check if admin wants to receive the message then I will fix it for him
                var additionalPaymentPlaceholders = new Dictionary<string, string>
                {
                    { "GuestName",    booking.GuestName ?? "" },
                    { "GuestPhone",   booking.GuestPhone ?? "" },
                    { "BookingId",    booking.Id.ToString() },
                    { "AmountPaid",   payment.Amount.ToString("0.000", CultureInfo.InvariantCulture) },
                    { "TotalPaid",    booking.TotalPaid.ToString("0.000", CultureInfo.InvariantCulture) },
                    { "TotalPrice",   booking.TotalPrice.ToString("0.000", CultureInfo.InvariantCulture) },
                    { "CheckInDate",  booking.CheckInDate.ToString("yyyy-MM-dd") },
                    { "CheckOutDate", booking.CheckOutDate.ToString("yyyy-MM-dd") },
                };
                var addlConfig = await _siteConfigService.GetConfigurationAsync();
                if (addlConfig.IsWhatsAppEnabled)
                {
                    var message = await _whatsAppTemplateService.RenderBilingualAsync("AdditionalPaymentConfirmation", additionalPaymentPlaceholders);
                    _messageQueue.EnqueueWhatsApp(booking.GuestPhone, message);
                }

                TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تمت عملية الدفع الإضافية بنجاح!" : "Additional payment completed successfully!";
            }
            else
            {
                booking.Status = BookingStatus.PaymentFailed;
                _unitOfWork.Booking.Update(booking);
                _unitOfWork.Save();

                string failureReason = !string.IsNullOrEmpty(result.FailureMessage) ? result.FailureMessage : result.StatusMessage;
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? $"فشل الدفع: {failureReason}" : $"Payment failed: {failureReason}";

                _logger.LogWarning("Additional payment failed for booking {BookingId}, SIPG Order: {OrderId}, Reason: {Reason}",
                    booking.Id, result.OrderId, failureReason);
            }

            return RedirectToAction("Index", "Home", new { area = "" });
        }

        /// <summary>
        /// POST: /Booking/AdditionalPaymentCancel
        /// SIPG Additional Payment cancellation callback
        /// </summary>
        [HttpPost]
        public IActionResult AdditionalPaymentCancel()
        {
            // Use the correct parameter names that SIPG actually sends
            string order_id = Request.Form["orderNo"].FirstOrDefault();
            string encResponse = Request.Form["encResp"].FirstOrDefault();

            if (string.IsNullOrEmpty(order_id) || string.IsNullOrEmpty(encResponse))
            {
                _logger.LogWarning("Missing required payment parameters for order {OrderId}", order_id);
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم استلام استجابة دفع غير صالحة. يرجى التواصل مع الدعم." : "Invalid payment response received. Please contact support.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            // Find the payment record using the SIPG order ID
            var payment = _unitOfWork.Payment.Get(p => p.SipgOrderId == order_id);
            if (payment == null)
            {
                _logger.LogError("Cancelled payment not found for SIPG order: {OrderId}", order_id);
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على الدفع الملغى." : "Cancelled payment not found.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            // Decrypt and parse the SIPG response
            var (success, result, errorMessage) = _sipgService.ProcessPaymentResponse(encResponse);
            if (!success || result == null)
            {
                _logger.LogError("Failed to process SIPG cancellation response for Order ID {OrderId}: {Error}", order_id, errorMessage);
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "فشلت معالجة الإلغاء. يرجى التواصل مع الدعم." : "Failed to process cancellation. Please contact support.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            // Update payment record
            payment.PaymentStatus = result.OrderStatus;
            payment.UpdatedAt = DateTime.UtcNow;
            payment.SipgTrackingId = result.TrackingId;
            payment.BankRefNo = result.BankRefNo;
            payment.PaymentMode = result.PaymentMode;
            payment.CardName = result.CardName;
            payment.StatusCode = result.StatusCode;
            payment.StatusMessage = result.StatusMessage;
            payment.FailureMessage = result.FailureMessage;
            payment.Currency = result.Currency;
            payment.TransactionDate = DateTime.TryParse(result.TransactionDate, out var transDate) ? transDate : null;
            payment.OrderDateTime = DateTime.TryParse(result.OrderDateTime, out var orderDate) ? orderDate : null;

            _unitOfWork.Payment.Update(payment);

            // Update booking status
            var booking = _unitOfWork.Booking.Get(b => b.Id == payment.BookingId);
            if (booking != null)
            {
                // Don't cancel confirmed bookings, just stop reprocessing
                if (booking.Status != BookingStatus.Confirmed)
                {
                    booking.Status = BookingStatus.PaymentPending;
                    _unitOfWork.Booking.Update(booking);
                }
            }

            _unitOfWork.Save();

            _logger.LogInformation("Additional payment was cancelled for Booking ID: {BookingId}, Order: {OrderId}", booking?.Id, order_id);

            TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم إلغاء دفعتك. يمكنك إعادة المحاولة إذا لزم الأمر." : "Your payment was cancelled. You may retry if needed.";
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        [HttpGet]
        public IActionResult GetChaletPricing(int chaletId)
        {
            // load chalet + adjustments in one trip
            var chalet = _unitOfWork.Chalet
                .Get(c => c.Id == chaletId,
                     includeProperties: "PriceAdjustments",
                     tracked: false);
            if (chalet == null)
                return NotFound();

            // project adjustments into a minimal DTO
            var adjustments = chalet.PriceAdjustments
                .Select(pa => new {
                    // HTML5 date input needs yyyy-MM-dd
                    startDate = pa.StartDate?.ToString("yyyy-MM-dd"),
                    endDate = pa.EndDate?.ToString("yyyy-MM-dd"),
                    adjustmentAmount = pa.AdjustmentAmount
                })
                .ToList();

            return Json(new
            {
                chalet.WeekdayPrice,
                chalet.WeekendPrice,
                chalet.SecurityDepositAmount,
                chalet.NumberOfGuests,
                chalet.Capacity,
                chalet.CapacityAr,
                chalet.AllowsChildren,
                priceAdjustments = adjustments
            });
        }

        [HttpGet]
        public IActionResult GetUnavailableDates(int chaletId, int? currentBookingId)
        {
            var unavailableDates = _unitOfWork.Booking.GetAll(b =>
                b.ChaletId == chaletId &&
                b.Status != BookingStatus.Cancelled &&
                b.Id != currentBookingId)
                .Select(b => new { start = b.CheckInDate, end = b.CheckOutDate.AddDays(-1) })
                .ToList();

            return Json(unavailableDates);
        }

        /// <summary>
        /// GET: /Booking/GetChaletModes?chaletId={id}
        /// Returns the booking mode configuration for a chalet (public endpoint for the guest booking form).
        /// </summary>
        [HttpGet]
        public IActionResult GetChaletModes(int chaletId)
        {
            var chalet = _unitOfWork.Chalet.Get(c => c.Id == chaletId, tracked: false);
            if (chalet == null) return Json(new { success = false });
            return Json(new
            {
                success = true,
                supportsFullDay = chalet.SupportsFullDay,
                supportsEveningSlot = chalet.SupportsEveningSlot,
                eveningSlotStart = chalet.EveningSlotStart?.ToString("HH:mm"),
                eveningSlotEnd = chalet.EveningSlotEnd?.ToString("HH:mm"),
                weekdayPrice = chalet.EveningSlotWeekdayPrice,
                weekendPrice = chalet.EveningSlotWeekendPrice,
                securityDeposit = chalet.EveningSlotSecurityDeposit ?? chalet.SecurityDepositAmount,
                bufferMinutes = chalet.BufferMinutes
            });
        }

        /// <summary>
        /// GET: /Booking/GetEveningSlotAvailability?chaletId={id}&amp;date={date}
        /// Checks whether the evening slot is available on a given date and returns pricing.
        /// </summary>
        [HttpGet]
        public IActionResult GetEveningSlotAvailability(int chaletId, DateTime date)
        {
            var chalet = _unitOfWork.Chalet.Get(c => c.Id == chaletId, tracked: false);
            if (chalet == null || !chalet.SupportsEveningSlot
                || chalet.EveningSlotStart == null || chalet.EveningSlotEnd == null)
                return Json(new { available = false, price = 0 });

            var slotStart = date.Date + chalet.EveningSlotStart.Value.ToTimeSpan();
            var slotEnd   = date.Date + chalet.EveningSlotEnd.Value.ToTimeSpan();

            var proposed = new Booking { BookingMode = BookingMode.EveningSlot, CheckInDate = slotStart, CheckOutDate = slotEnd };
            var candidates = _unitOfWork.Booking.GetAll(b =>
                b.ChaletId == chaletId && b.Status != BookingStatus.Cancelled).ToList();

            bool available = !HasTimeConflict(proposed, candidates, chalet);
            bool isWeekend = date.DayOfWeek == DayOfWeek.Thursday || date.DayOfWeek == DayOfWeek.Friday;
            decimal price = (isWeekend ? chalet.EveningSlotWeekendPrice : chalet.EveningSlotWeekdayPrice) ?? 0m;

            return Json(new
            {
                available,
                price,
                slotStart = chalet.EveningSlotStart.Value.ToString("HH:mm"),
                slotEnd   = chalet.EveningSlotEnd.Value.ToString("HH:mm")
            });
        }

        /// <summary>
        /// GET: /Booking/GetUnavailableEveningDates?chaletId={id}&amp;currentBookingId={id}
        /// Returns date strings (yyyy-MM-dd) where the evening slot cannot be booked.
        /// Blocks dates with EveningSlot bookings and every night of FullDay bookings (excluding checkout day).
        /// </summary>
        [HttpGet]
        public IActionResult GetUnavailableEveningDates(int chaletId, int? currentBookingId)
        {
            var chalet = _unitOfWork.Chalet.Get(c => c.Id == chaletId, tracked: false);
            if (chalet == null || !chalet.SupportsEveningSlot
                || chalet.EveningSlotStart == null || chalet.EveningSlotEnd == null)
                return Json(Array.Empty<string>());

            var rangeStart = DateTime.Today;
            var rangeEnd   = DateTime.Today.AddMonths(6);

            var bookings = _unitOfWork.Booking.GetAll(b =>
                b.ChaletId == chaletId &&
                b.Status != BookingStatus.Cancelled &&
                b.Id != currentBookingId &&
                b.CheckOutDate > rangeStart &&
                b.CheckInDate  < rangeEnd).ToList();

            var blocked = new HashSet<string>();
            foreach (var b in bookings)
            {
                if (b.BookingMode == BookingMode.EveningSlot)
                {
                    blocked.Add(b.CheckInDate.Date.ToString("yyyy-MM-dd"));
                }
                else
                {
                    // FullDay: block every night guests are present; checkout day is free
                    for (var d = b.CheckInDate.Date; d < b.CheckOutDate.Date; d = d.AddDays(1))
                        blocked.Add(d.ToString("yyyy-MM-dd"));
                }
            }

            return Json(blocked.OrderBy(d => d));
        }

        /// <summary>
        /// GET: /Booking/GetMonthAvailability?chaletId={id}&amp;month={m}&amp;year={y}
        /// Returns per-day availability state for a calendar month.
        /// States: "free", "partial" (evening slot booked, FullDay checkout/checkin possible), "full" (FullDay guests present all day)
        /// </summary>
        [HttpGet]
        public IActionResult GetMonthAvailability(int chaletId, int month, int year)
        {
            var chalet = _unitOfWork.Chalet.Get(c => c.Id == chaletId, tracked: false);
            if (chalet == null) return Json(new { });

            var monthStart = new DateTime(year, month, 1);
            var monthEnd   = monthStart.AddMonths(1);

            var bookings = _unitOfWork.Booking.GetAll(b =>
                b.ChaletId == chaletId &&
                b.Status != BookingStatus.Cancelled &&
                b.CheckOutDate > monthStart &&
                b.CheckInDate  < monthEnd).ToList();

            var result = new Dictionary<string, string>();
            for (var day = monthStart; day < monthEnd; day = day.AddDays(1))
            {
                bool hasFullDay = bookings.Any(b =>
                    b.BookingMode == BookingMode.FullDay &&
                    b.CheckInDate.Date <= day.Date && b.CheckOutDate.Date > day.Date);

                bool hasEvening = bookings.Any(b =>
                    b.BookingMode == BookingMode.EveningSlot &&
                    b.CheckInDate.Date == day.Date);

                result[day.ToString("yyyy-MM-dd")] = hasFullDay ? "full" : (hasEvening ? "partial" : "free");
            }

            return Json(result);
        }

        #region Helper Methods

        private record PriceBreakdown(decimal ChaletPrice, decimal MealsTotal, decimal DiscountAmount, decimal Total);

        private PriceBreakdown CalculatePriceBreakdown(Booking booking, Chalet chalet, List<DinnerOption> dinnerOptions,
            Coupon? coupon = null, MealSelectionViewModel? mealSelectionViewModel = null)
        {
            // Calculate base chalet price
            decimal chaletPrice = 0;

            if (booking.BookingMode == BookingMode.EveningSlot)
            {
                bool isWeekend = booking.CheckInDate.DayOfWeek == DayOfWeek.Thursday
                              || booking.CheckInDate.DayOfWeek == DayOfWeek.Friday;
                chaletPrice = (isWeekend
                    ? chalet.EveningSlotWeekendPrice
                    : chalet.EveningSlotWeekdayPrice) ?? 0m;

                foreach (var adjustment in chalet.PriceAdjustments)
                {
                    if (booking.CheckInDate.Date >= adjustment.StartDate?.Date &&
                        booking.CheckInDate.Date <= adjustment.EndDate?.Date)
                        chaletPrice += adjustment.AdjustmentAmount;
                }
            }
            else
            {
                DateTime currentDate = booking.CheckInDate.Date;
                while (currentDate < booking.CheckOutDate.Date)
                {
                    bool isWeekend = currentDate.DayOfWeek == DayOfWeek.Thursday || currentDate.DayOfWeek == DayOfWeek.Friday;
                    decimal basePrice = isWeekend ? chalet.WeekendPrice : chalet.WeekdayPrice;

                    decimal adjustmentAmount = 0;
                    foreach (var adjustment in chalet.PriceAdjustments)
                    {
                        if (currentDate >= adjustment.StartDate?.Date && currentDate <= adjustment.EndDate?.Date)
                            adjustmentAmount += adjustment.AdjustmentAmount;
                    }

                    chaletPrice += basePrice + adjustmentAmount;
                    currentDate = currentDate.AddDays(1);
                }
            }

            // Calculate dinner total price (old system)
            decimal dinnerPrice = 0;
            foreach (var dinner in dinnerOptions)
                dinnerPrice += dinner.Price * dinner.PlateCount;

            // Calculate meal selection price using navigation properties
            decimal mealSelectionPrice = 0;

            if (booking.BookingMealSelections?.Any() == true)
            {
                foreach (var bookingMealSelection in booking.BookingMealSelections)
                {
                    if (bookingMealSelection.BreakfastTypeId.HasValue && booking.BookingMode != BookingMode.EveningSlot)
                    {
                        var breakfast = _unitOfWork.MealType.Get(m => m.Id == bookingMealSelection.BreakfastTypeId.Value, tracked: false);
                        mealSelectionPrice += breakfast?.Price ?? 0;
                    }

                    if (bookingMealSelection.DinnerTypeId.HasValue)
                    {
                        var dinner = _unitOfWork.MealType.Get(m => m.Id == bookingMealSelection.DinnerTypeId.Value, tracked: false);
                        mealSelectionPrice += dinner?.Price ?? 0;
                    }
                }
            }

            if (booking.BookingAddOnSelections?.Any() == true)
            {
                foreach (var addonSelection in booking.BookingAddOnSelections)
                {
                    var addon = _unitOfWork.AddOn.Get(a => a.Id == addonSelection.AddOnId, tracked: false);
                    mealSelectionPrice += (addon?.Price ?? 0) * addonSelection.Quantity;
                }
            }

            decimal mealsTotal = dinnerPrice + mealSelectionPrice;
            decimal subtotal = chaletPrice + mealsTotal;

            // Apply coupon discount
            decimal discountAmount = 0;
            if (coupon != null && coupon.IsActive)
            {
                bool couponValid = (!coupon.ExpiryDate.HasValue || coupon.ExpiryDate.Value >= DateTime.Today)
                    && (!coupon.StartDate.HasValue || booking.CheckInDate.Date >= coupon.StartDate.Value.Date)
                    && (!coupon.EndDate.HasValue || booking.CheckInDate.Date <= coupon.EndDate.Value.Date);

                if (couponValid)
                {
                    if (subtotal >= coupon.MinAmount)
                    {
                        if (coupon.Type == CouponType.Percentage)
                            discountAmount = (chaletPrice * coupon.Value) / 100;
                        else
                            discountAmount = coupon.Value;

                        discountAmount = Math.Min(discountAmount, chaletPrice);
                    }
                }
            }

            return new PriceBreakdown(chaletPrice, mealsTotal, discountAmount, subtotal - discountAmount);
        }

        private decimal CalculateTotalPrice(Booking booking, Chalet chalet, List<DinnerOption> dinnerOptions,
            Coupon? coupon = null, MealSelectionViewModel? mealSelectionViewModel = null)
        {
            return CalculatePriceBreakdown(booking, chalet, dinnerOptions, coupon, mealSelectionViewModel).Total;
        }

        /// <summary>
        /// Returns the actual physical occupancy range for a booking, including the cleaning buffer.
        /// FullDay: reconstructed from the chalet's CheckInTime/CheckOutTime.
        /// EveningSlot: times are stored directly in CheckInDate/CheckOutDate.
        /// </summary>
        private static (DateTime Start, DateTime End) GetOccupancyRange(Booking b, Chalet c)
        {
            if (b.BookingMode == BookingMode.EveningSlot)
                return (b.CheckInDate, b.CheckOutDate.AddMinutes(c.BufferMinutes));

            return (b.CheckInDate.Date + c.CheckInTime.ToTimeSpan(),
                    b.CheckOutDate.Date + c.CheckOutTime.ToTimeSpan() + TimeSpan.FromMinutes(c.BufferMinutes));
        }

        /// <summary>
        /// Returns true if the proposed booking overlaps (time-aware) with any candidate booking.
        /// Buffer is applied to existing bookings only, not to the proposed booking.
        /// </summary>
        private static bool HasTimeConflict(Booking proposed, IEnumerable<Booking> candidates, Chalet chalet)
        {
            var proposedStart = proposed.BookingMode == BookingMode.EveningSlot
                ? proposed.CheckInDate
                : proposed.CheckInDate.Date + chalet.CheckInTime.ToTimeSpan();
            var proposedEnd = proposed.BookingMode == BookingMode.EveningSlot
                ? proposed.CheckOutDate
                : proposed.CheckOutDate.Date + chalet.CheckOutTime.ToTimeSpan();

            return candidates.Any(b =>
            {
                var (s, e) = GetOccupancyRange(b, chalet);
                return proposedStart < e && proposedEnd > s;
            });
        }

        private bool IsBookingAvailable(int chaletId, DateTime checkIn, DateTime checkOut)
        {
            var conflictingBookings = _unitOfWork.Booking.GetAll(b =>
                b.ChaletId == chaletId &&
                b.Status != BookingStatus.Cancelled &&
                (checkIn < b.CheckOutDate && checkOut > b.CheckInDate)
            );
            return !conflictingBookings.Any();
        }

        public BookingVM ReconstructBookingVM(Booking booking)
        {
            var chalet = _unitOfWork.Chalet.Get(c => c.Id == booking.ChaletId);
            var dinnerOptions = _unitOfWork.BookingDinnerOption
                .GetAll(bdo => bdo.BookingId == booking.Id, includeProperties: "DinnerOption")
                .Select(bdo => new DinnerOption
                {
                    Id = bdo.DinnerOption.Id,
                    Name = bdo.DinnerOption.Name,
                    NameAr = bdo.DinnerOption.NameAr,
                    Description = bdo.DinnerOption.Description,
                    DescriptionAr = bdo.DinnerOption.DescriptionAr,
                    Price = bdo.DinnerOption.Price,
                    PlateCount = bdo.PlateCount
                }).ToList();

            var vm = new BookingVM
            {
                Booking = booking,
                Chalet = chalet,
                DinnerOptions = dinnerOptions,
                PreselectedChaletName = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? chalet.NameAr : chalet.Name
            };

            // Add coupon information
            if (!string.IsNullOrEmpty(booking.CouponCode))
            {
                var coupon = _unitOfWork.Coupon.Get(c => c.Code == booking.CouponCode);
                if (coupon != null
                    && (!coupon.ExpiryDate.HasValue || coupon.ExpiryDate.Value >= DateTime.Today)
                    && (!coupon.StartDate.HasValue || booking.CheckInDate.Date >= coupon.StartDate.Value.Date)
                    && (!coupon.EndDate.HasValue || booking.CheckInDate.Date <= coupon.EndDate.Value.Date))
                {
                    vm.CouponCode = coupon.Code;
                    vm.AppliedCoupon = coupon;
                }
            }

            return vm;
        }

        // new meal selection methods:
        private MealSelectionViewModel InitializeMealSelection(int chaletId, DateTime checkIn, DateTime checkOut)
        {
            var mealSelection = new MealSelectionViewModel
            {
                ChaletId = chaletId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                UseNewMealSystem = true
            };

            // Get chalet info
            var chalet = _unitOfWork.Chalet.Get(c => c.Id == chaletId);
            if (chalet != null)
            {
                mealSelection.ChaletCapacity = chalet.NumberOfGuests;
            }

            // Initialize daily selections
            mealSelection.InitializeDailySelections();

            // Load available meals
            LoadAvailableMeals(mealSelection);

            return mealSelection;
        }
        private void LoadAvailableMeals(MealSelectionViewModel mealSelection)
        {
            var chalet = _unitOfWork.Chalet.Get(c => c.Id == mealSelection.ChaletId);
            if (chalet == null) return;

            // Get configured meal IDs for this chalet
            var configuredMealIds = _unitOfWork.ChaletMealConfig
                .GetAll(c => c.ChaletId == mealSelection.ChaletId && c.IsActive)
                .Select(c => c.MealTypeId)
                .ToList();

            // Get meals that are:
            // 1. Configured for this chalet
            // 2. Are active
            var availableMeals = _unitOfWork.MealType.GetAll(
                m => m.IsActive &&
                     configuredMealIds.Contains(m.Id),
                tracked: false
            ).ToList();

            var mealViewModels = availableMeals.Select(meal => new MealTypeViewModel
            {
                Id = meal.Id,
                Name = meal.Name,
                NameAr = meal.NameAr,
                Description = meal.Description,
                DescriptionAr = meal.DescriptionAr,
                Price = meal.Price,
                ImageUrl = meal.ImageUrl,
                MealCategory = meal.MealCategory,
                DinnerType = meal.DinnerType,
                Source = meal.Source,
                ServingSize = meal.ServingSize,
                ExpensePerUnit = meal.ExpensePerUnit,
                IsActive = meal.IsActive
            }).ToList();

            mealSelection.AvailableBreakfasts = mealViewModels
                .Where(m => m.MealCategory == "breakfast")
                .ToList();

            mealSelection.AvailableDinners = mealViewModels
                .Where(m => m.MealCategory == "dinner")
                .ToList();

            var addOns = _unitOfWork.AddOn.GetActiveAddOns();
            mealSelection.AvailableAddOns = addOns.Select(addon => new AddOnViewModel
            {
                Id = addon.Id,
                Name = addon.Name,
                NameAr = addon.NameAr,
                Price = addon.Price,
                ImageUrl = addon.ImageUrl,
                Source = addon.Source,
                Quantity = 1,
                ExpensePerUnit = addon.ExpensePerUnit,
                IsActive = addon.IsActive
            }).ToList();
        }
        private void RestoreExistingMealSelections(BookingVM bookingVM)
        {
            if (bookingVM.MealSelection == null || bookingVM.Booking?.Id <= 0) return;

            // Get existing meal selections from database
            var existingMeals = _unitOfWork.BookingMealSelection.GetByBookingId(bookingVM.Booking.Id);
            var existingAddOns = _unitOfWork.BookingAddOnSelection.GetByBookingId(bookingVM.Booking.Id);

            // Restore daily meal selections
            foreach (var dailySelection in bookingVM.MealSelection.DailySelections)
            {
                var existingMeal = existingMeals.FirstOrDefault(m => m.Date.Date == dailySelection.Date.Date);
                if (existingMeal != null)
                {
                    dailySelection.SelectedBreakfastId = existingMeal.BreakfastTypeId;
                    dailySelection.SelectedDinnerId = existingMeal.DinnerTypeId;
                }

                // Restore add-ons for THIS SPECIFIC DATE only
                var addOnsForThisDate = existingAddOns.Where(a => a.Date.Date == dailySelection.Date.Date);
                foreach (var existingAddOn in addOnsForThisDate)
                {
                    dailySelection.SelectedAddOns.Add(new SelectedAddOnViewModel
                    {
                        AddOnId = existingAddOn.AddOnId,
                        Name = existingAddOn.AddOn.Name,
                        NameAr = existingAddOn.AddOn.NameAr,
                        Price = existingAddOn.AddOn.Price,
                        Quantity = existingAddOn.Quantity,
                        Source = existingAddOn.AddOn.Source
                    });
                }
            }
        }

        [HttpGet]
        public IActionResult GetChaletMealData(int chaletId, DateTime checkIn, DateTime checkOut)
        {
            try
            {
                var mealSelection = InitializeMealSelection(chaletId, checkIn, checkOut);

                return Json(new
                {
                    success = true,
                    mealSelection
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting chalet meal data for chaletId: {ChaletId}", chaletId);
                return Json(new { success = false, message = "Error loading meal data" });
            }
        }

        // START: BookingReview Helper Methods
        private Chalet ReloadChalet(Chalet chalet)
        {
            if (chalet == null) return null;

            return _unitOfWork.Chalet.Get(
                c => c.Id == chalet.Id,
                includeProperties: "PriceAdjustments",
                tracked: false);
        }
        private void ReloadAddOnsForTempData(BookingVM bookingVM)
        {
            if (bookingVM?.MealSelection?.DailySelections == null) return;

            var addOnIds = bookingVM.MealSelection.DailySelections
                .SelectMany(d => d.SelectedAddOns ?? Enumerable.Empty<SelectedAddOnViewModel>())
                .Select(a => a.AddOnId)
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (!addOnIds.Any()) return;

            var fullAddOns = _unitOfWork.AddOn
                .GetAll(a => addOnIds.Contains(a.Id), tracked: false)
                .ToDictionary(a => a.Id, a => a);

            foreach (var daily in bookingVM.MealSelection.DailySelections)
            {
                if (daily.SelectedAddOns == null) continue;

                foreach (var sel in daily.SelectedAddOns)
                {
                    if (!fullAddOns.TryGetValue(sel.AddOnId, out var full))
                    {
                        _logger.LogWarning("AddOn {AddOnId} not found when reloading details.", sel.AddOnId);
                        continue;
                    }

                    sel.Name = full.Name;
                    sel.NameAr = full.NameAr;
                    sel.Price = full.Price;
                    sel.Source = full.Source;
                }
            }
        }
        private void ValidateCoupon(BookingVM bookingVM, Booking booking)
        {
            if (string.IsNullOrEmpty(bookingVM.CouponCode)) return;

            var coupon = _unitOfWork.Coupon.Get(c => c.Code == bookingVM.CouponCode && c.IsActive);
            if (coupon != null
                && (!coupon.ExpiryDate.HasValue || coupon.ExpiryDate.Value >= DateTime.Today)
                && (!coupon.StartDate.HasValue || booking.CheckInDate.Date >= coupon.StartDate.Value.Date)
                && (!coupon.EndDate.HasValue || booking.CheckInDate.Date <= coupon.EndDate.Value.Date))
            {
                return; // valid
            }

            // Invalidate coupon
            bookingVM.CouponCode = null;
            bookingVM.AppliedCoupon = null;

            var updatedPrice = CalculateTotalPrice(
                bookingVM.Booking,
                bookingVM.Chalet,
                bookingVM.DinnerOptions?.Where(d => d.PlateCount > 0).ToList() ?? new List<DinnerOption>());

            bookingVM.Booking.TotalPrice = updatedPrice + bookingVM.Booking.SecurityDepositAmount;

            booking.CouponCode = null;
            booking.CouponDiscount = 0;
            booking.TotalPrice = updatedPrice;
            _unitOfWork.Booking.Update(booking);
            _unitOfWork.Save();

            TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "القسيمة المطبقة مسبقاً لم تعد صالحة وتم إزالتها." : "The previously applied coupon is no longer valid and has been removed.";
        }
        private BookingVM BuildBookingVmFromDb(Booking existingBooking)
        {
            var vm = new BookingVM
            {
                Booking = existingBooking,
                Chalet = existingBooking.Chalet,
                CouponCode = existingBooking.CouponCode
            };

            // Dinner options
            if (existingBooking.BookingDinnerOptions != null)
            {
                vm.DinnerOptions = existingBooking.BookingDinnerOptions
                    .Select(bdo => new DinnerOption
                    {
                        Id = bdo.DinnerOptionId,
                        Name = bdo.DinnerOption.Name,
                        NameAr = bdo.DinnerOption.NameAr,
                        Description = bdo.DinnerOption.Description,
                        DescriptionAr = bdo.DinnerOption.DescriptionAr,
                        Price = bdo.DinnerOption.Price,
                        PlateCount = bdo.PlateCount
                    }).ToList();
            }

            // Meals + AddOns
            LoadMealsAndAddOns(vm, existingBooking);

            if (!string.IsNullOrEmpty(vm.CouponCode))
            {
                vm.AppliedCoupon = _unitOfWork.Coupon.Get(c => c.Code == vm.CouponCode);
            }

            return vm;
        }
        private void LoadMealsAndAddOns(BookingVM vm, Booking existingBooking)
        {
            var existingMealSelections = _unitOfWork.BookingMealSelection.GetAll(
                bms => bms.BookingId == existingBooking.Id,
                includeProperties: "BreakfastType,DinnerType",
                tracked: false).ToList();

            var existingAddOnSelections = _unitOfWork.BookingAddOnSelection.GetAll(
                bas => bas.BookingId == existingBooking.Id,
                includeProperties: "AddOn",
                tracked: false).ToList();

            var allMealTypes = _unitOfWork.MealType.GetAll(m => m.IsActive, tracked: false).ToList();
            var allBreakfasts = allMealTypes.Where(m => m.MealCategory == "breakfast").ToList();
            var allDinners = allMealTypes.Where(m => m.MealCategory == "dinner").ToList();

            if (!existingMealSelections.Any() && !existingAddOnSelections.Any()) return;

            vm.MealSelection = new MealSelectionViewModel
            {
                UseNewMealSystem = true,
                DailySelections = new List<DailyMealSelectionViewModel>(),
                AvailableBreakfasts = allBreakfasts.Select(MapMealType).ToList(),
                AvailableDinners = allDinners.Select(MapMealType).ToList()
            };

            var mealDates = existingMealSelections.Select(m => m.Date.Date)
                .Union(existingAddOnSelections.Select(a => a.Date.Date))
                .Distinct()
                .OrderBy(d => d);

            foreach (var date in mealDates)
            {
                var dailyMeal = existingMealSelections.FirstOrDefault(m => m.Date.Date == date);
                var dailyAddOns = existingAddOnSelections.Where(a => a.Date.Date == date).ToList();

                var dailySelection = new DailyMealSelectionViewModel
                {
                    Date = date,
                    SelectedBreakfastId = dailyMeal?.BreakfastTypeId,
                    SelectedDinnerId = dailyMeal?.DinnerTypeId,
                    SelectedAddOns = dailyAddOns.Select(a => new SelectedAddOnViewModel
                    {
                        AddOnId = a.AddOnId,
                        Name = a.AddOn.Name,
                        NameAr = a.AddOn.NameAr,
                        Price = a.AddOn.Price,
                        Quantity = a.Quantity,
                        Source = a.AddOn.Source
                    }).ToList()
                };

                vm.MealSelection.DailySelections.Add(dailySelection);
            }
        }
        private MealTypeViewModel MapMealType(MealType m) => new MealTypeViewModel
        {
            Id = m.Id,
            Name = m.Name,
            NameAr = m.NameAr,
            Description = m.Description,
            DescriptionAr = m.DescriptionAr,
            Price = m.Price,
            ImageUrl = m.ImageUrl,
            MealCategory = m.MealCategory,
            DinnerType = m.DinnerType,
            Source = m.Source
        };
        private void ClearExistingMealAndAddOnSelections(BookingVM model)
        {
            if (model.Booking?.Id > 0)
            {
                // Remove existing meal selections
                var existingMeals = _unitOfWork.BookingMealSelection
                    .GetAll(bms => bms.BookingId == model.Booking.Id)
                    .ToList();

                if (existingMeals.Any())
                {
                    _unitOfWork.BookingMealSelection.RemoveRange(existingMeals);
                }

                // Remove existing add-on selections
                var existingAddOns = _unitOfWork.BookingAddOnSelection
                    .GetAll(bas => bas.BookingId == model.Booking.Id)
                    .ToList();

                if (existingAddOns.Any())
                {
                    _unitOfWork.BookingAddOnSelection.RemoveRange(existingAddOns);
                }

                _unitOfWork.Save();
            }
        }
        private BookingVM CreateBookingVMForNotifications(int bookingId)
        {
            // dinner to be removed
            var bookingWithDetails = _unitOfWork.Booking.Get(
                b => b.Id == bookingId,
                includeProperties: "Chalet,BookingDinnerOptions.DinnerOption,BookingMealSelections.BreakfastType,BookingMealSelections.DinnerType,BookingAddOnSelections.AddOn",
                tracked: false);

            if (bookingWithDetails == null) return null;

            var vm = new BookingVM
            {
                Booking = bookingWithDetails,
                Chalet = bookingWithDetails.Chalet,
                DinnerOptions = bookingWithDetails.BookingDinnerOptions
                    .Select(bdo => new DinnerOption
                    {
                        Id = bdo.DinnerOptionId,
                        Name = bdo.DinnerOption.Name,
                        NameAr = bdo.DinnerOption.NameAr,
                        PlateCount = bdo.PlateCount
                    }).ToList()
            };

            PrepareMealDataForNotifications(vm, bookingWithDetails);
            return vm;
        }
        private void PrepareMealDataForNotifications(BookingVM vm, Booking bookingWithDetails)
        {
            if (bookingWithDetails.BookingMealSelections?.Any() != true &&
                bookingWithDetails.BookingAddOnSelections?.Any() != true)
            {
                return;
            }

            vm.MealSelection = new MealSelectionViewModel
            {
                UseNewMealSystem = true,
                DailySelections = new List<DailyMealSelectionViewModel>()
            };

            var mealsByDate = bookingWithDetails.BookingMealSelections
                .GroupBy(ms => ms.Date.Date)
                .ToDictionary(g => g.Key, g => g.First());

            var addonsByDate = bookingWithDetails.BookingAddOnSelections
                .GroupBy(aos => aos.Date.Date)
                .ToDictionary(g => g.Key, g => g.ToList());

            for (var date = vm.Booking.CheckInDate.Date; date < vm.Booking.CheckOutDate.Date; date = date.AddDays(1))
            {
                var dailySelection = new DailyMealSelectionViewModel
                {
                    Date = date,
                    SelectedAddOns = new List<SelectedAddOnViewModel>()
                };

                if (mealsByDate.TryGetValue(date, out var mealSelection))
                {
                    dailySelection.SelectedBreakfastId = mealSelection.BreakfastTypeId;
                    dailySelection.SelectedDinnerId = mealSelection.DinnerTypeId;
                    dailySelection.BreakfastTypeName = mealSelection.BreakfastType?.Name;
                    dailySelection.BreakfastTypeNameAr = mealSelection.BreakfastType?.NameAr;
                    dailySelection.DinnerTypeName = mealSelection.DinnerType?.Name;
                    dailySelection.DinnerTypeNameAr = mealSelection.DinnerType?.NameAr;
                }

                if (addonsByDate.TryGetValue(date, out var addons))
                {
                    dailySelection.SelectedAddOns = addons.Select(addon => new SelectedAddOnViewModel
                    {
                        AddOnId = addon.AddOnId,
                        Name = addon.AddOn.Name,
                        NameAr = addon.AddOn.NameAr,
                        Price = addon.AddOn.Price,
                        Quantity = addon.Quantity
                    }).ToList();
                }

                vm.MealSelection.DailySelections.Add(dailySelection);
            }
        }
        // END
        #endregion

        #region WhatsApp Placeholder Helpers
        private static Dictionary<string, string> BuildBookingPlaceholders(BookingVM vm)
        {
            bool showPrice = !(vm.Booking?.IsFromBookingCom ?? false);
            string price = vm.Booking?.TotalPrice.ToString("0.000", CultureInfo.InvariantCulture) ?? "";

            string priceLineAr = showPrice ? $"💵 **السعر الإجمالي**: {price} ريال عماني\n" : "";
            string priceLineEn = showPrice ? $"💵 **Total Price**: {price} OMR\n" : "";

            // For EveningSlot bookings, include slot time in the date display
            bool isEvening = vm.Booking?.BookingMode == BookingMode.EveningSlot;
            string checkInDateEn, checkInDateAr, checkOutDateEn, checkOutDateAr;
            string checkInTimeEn, checkInTimeAr, checkOutTimeEn, checkOutTimeAr;

            if (isEvening && vm.Booking != null)
            {
                string slotStartEn = vm.Booking.CheckInDate.ToString("hh:mm tt", CultureInfo.InvariantCulture);
                string slotEndEn   = vm.Booking.CheckOutDate.ToString("hh:mm tt", CultureInfo.InvariantCulture);
                string slotStartAr = vm.Booking.CheckInDate.ToString("hh:mm tt", new CultureInfo("ar-SA"));
                string slotEndAr   = vm.Booking.CheckOutDate.ToString("hh:mm tt", new CultureInfo("ar-SA"));
                string dateEn      = vm.Booking.CheckInDate.ToString("yyyy-MM-dd");

                checkInDateEn  = $"{dateEn} — Evening ({slotStartEn}–{slotEndEn})";
                checkInDateAr  = $"{dateEn} — مسائي ({slotStartAr}–{slotEndAr})";
                checkOutDateEn = checkInDateEn;
                checkOutDateAr = checkInDateAr;
                checkInTimeEn  = slotStartEn;
                checkInTimeAr  = slotStartAr;
                checkOutTimeEn = slotEndEn;
                checkOutTimeAr = slotEndAr;
            }
            else
            {
                checkInDateEn  = vm.Booking?.CheckInDate.ToString("yyyy-MM-dd") ?? "";
                checkInDateAr  = checkInDateEn;
                checkOutDateEn = vm.Booking?.CheckOutDate.ToString("yyyy-MM-dd") ?? "";
                checkOutDateAr = checkOutDateEn;
                checkInTimeEn  = vm.Chalet?.CheckInTime.ToString("hh:mm tt", CultureInfo.InvariantCulture) ?? "";
                checkInTimeAr  = vm.Chalet?.CheckInTime.ToString("hh:mm tt", new CultureInfo("ar-SA")) ?? "";
                checkOutTimeEn = vm.Chalet?.CheckOutTime.ToString("hh:mm tt", CultureInfo.InvariantCulture) ?? "";
                checkOutTimeAr = vm.Chalet?.CheckOutTime.ToString("hh:mm tt", new CultureInfo("ar-SA")) ?? "";
            }

            return new Dictionary<string, string>
            {
                { "GuestName",      vm.Booking?.GuestName ?? "" },
                { "GuestPhone",     vm.Booking?.GuestPhone ?? "" },
                { "ChaletName",     vm.Chalet?.Name ?? "" },
                { "ChaletNameAr",   vm.Chalet?.NameAr ?? "" },
                { "CheckInDate",    checkInDateEn },
                { "CheckInDateAr",  checkInDateAr },
                { "CheckOutDate",   checkOutDateEn },
                { "CheckOutDateAr", checkOutDateAr },
                { "CheckInTime",    checkInTimeEn },
                { "CheckOutTime",   checkOutTimeEn },
                { "CheckInTimeAr",  checkInTimeAr },
                { "CheckOutTimeAr", checkOutTimeAr },
                { "NumberOfGuests", vm.Booking?.NumberOfGuests.ToString() ?? "" },
                { "TotalPrice",     price },
                { "PriceLineAr",    priceLineAr },
                { "PriceLineEn",    priceLineEn },
                { "MealDetailsAr",  BuildMealDetailsAr(vm.MealSelection) },
                { "MealDetailsEn",  BuildMealDetailsEn(vm.MealSelection) },
                { "GateSimNumber",  vm.Chalet?.GateSimNumber ?? "" },
                { "IsPartialPayment",        (vm.Booking?.IsPartialPayment ?? false).ToString() },
                { "InitialPaymentAmount",    vm.Booking?.InitialPaymentAmount.ToString("0.000", CultureInfo.InvariantCulture) ?? "" },
                { "RemainingBalance",        vm.Booking?.RemainingBalance.ToString("0.000", CultureInfo.InvariantCulture) ?? "" },
                { "PaymentTypeEn",           (vm.Booking?.IsPartialPayment ?? false) ? "Initial Payment" : "Full Payment" },
                { "PaymentTypeAr",           (vm.Booking?.IsPartialPayment ?? false) ? "دفعة أولية" : "دفعة كاملة" },
            };
        }

        private static string BuildMealDetailsAr(MealSelectionViewModel mealSelection)
        {
            if (mealSelection?.UseNewMealSystem != true || !(mealSelection.DailySelections?.Any() == true))
                return "";

            return "📅 **تفاصيل الوجبات اليومية**:\n" +
                string.Join("\n", mealSelection.DailySelections.Select(d =>
                    $"📍 {d.Date:yyyy-MM-dd}:\n" +
                    (d.BreakfastTypeNameAr != null ? $"  🍳 إفطار: {d.BreakfastTypeNameAr}\n" : "  🍳 إفطار: غير محدد\n") +
                    (d.DinnerTypeNameAr != null ? $"  🍽️ عشاء: {d.DinnerTypeNameAr}\n" : "  🍽️ عشاء: غير محدد\n") +
                    (d.SelectedAddOns?.Any() == true
                        ? $"  ➕ إضافات: {string.Join(", ", d.SelectedAddOns.Select(a => $"{a.NameAr} (الكمية: {a.Quantity})"))}\n"
                        : "")
                ));
        }

        private static string BuildMealDetailsEn(MealSelectionViewModel mealSelection)
        {
            if (mealSelection?.UseNewMealSystem != true || !(mealSelection.DailySelections?.Any() == true))
                return "";

            return "📅 **Daily Meal Details**:\n" +
                string.Join("\n", mealSelection.DailySelections.Select(d =>
                    $"📍 {d.Date:yyyy-MM-dd}:\n" +
                    (d.BreakfastTypeName != null ? $"  🍳 Breakfast: {d.BreakfastTypeName}\n" : "  🍳 Breakfast: Not selected\n") +
                    (d.DinnerTypeName != null ? $"  🍽️ Dinner: {d.DinnerTypeName}\n" : "  🍽️ Dinner: Not selected\n") +
                    (d.SelectedAddOns?.Any() == true
                        ? $"  ➕ Add-ons: {string.Join(", ", d.SelectedAddOns.Select(a => $"{a.Name} (Qty: {a.Quantity})"))}\n"
                        : "")
                ));
        }
        #endregion

        #region Booking Recovery

        /// <summary>POST: Looks up active bookings by phone number for the recovery flow.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LookupBooking(string query)
        {
            var config = await _siteConfigService.GetConfigurationAsync();
            if (!config.IsBookingLookupEnabled)
                return NotFound();

            // Basic rate limiting: max 5 lookups per IP per 10 minutes
            string ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            string cacheKey = $"lookup_rl_{ip}";
            int attempts = _memoryCache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
                return 0;
            });

            if (attempts >= 5)
                return Json(new { rateLimited = true });

            _memoryCache.Set(cacheKey, attempts + 1, TimeSpan.FromMinutes(10));

            if (string.IsNullOrWhiteSpace(query))
                return Json(new { bookings = Array.Empty<object>() });

            query = query.Trim();

            var activeStatuses = new[]
            {
                BookingStatus.Pending, BookingStatus.Confirmed, BookingStatus.PaymentPending,
                BookingStatus.PaymentProcessing, BookingStatus.AwaitingPaymentVerification,
                BookingStatus.PaymentFailed
            };

            IEnumerable<Booking> matches = _unitOfWork.Booking.GetAll(
                b => b.GuestPhone.Contains(query) && activeStatuses.Contains(b.Status),
                includeProperties: "Chalet");

            bool isArabic = CultureInfo.CurrentCulture.Name.StartsWith("ar");

            var result = matches
                .OrderByDescending(b => b.CreatedAt)
                .Take(10)
                .Select(b =>
                {
                    // Determine redirect URL based on status
                    string redirectUrl = b.Status switch
                    {
                        BookingStatus.AwaitingPaymentVerification when !string.IsNullOrEmpty(b.ConfirmationToken)
                            => Url.Action("BookingConfirmation", "Booking", new { area = "", id = b.Id, token = b.ConfirmationToken }),
                        BookingStatus.Confirmed when !string.IsNullOrEmpty(b.ConfirmationToken)
                            => Url.Action("BookingConfirmation", "Booking", new { area = "", id = b.Id, token = b.ConfirmationToken }),
                        BookingStatus.Pending when b.PaymentMethod == PaymentMethod.ManualTransfer && !string.IsNullOrEmpty(b.ReviewToken)
                            => Url.Action("ManualPayment", "Booking", new { area = "", id = b.Id, token = b.ReviewToken }),
                        BookingStatus.PaymentFailed when b.PaymentMethod == PaymentMethod.ManualTransfer && !string.IsNullOrEmpty(b.ReviewToken)
                            => Url.Action("RetryPaymentReceipt", "Booking", new { area = "", id = b.Id, token = b.ReviewToken }),
                        _ when !string.IsNullOrEmpty(b.ReviewToken)
                            => Url.Action("BookingReview", "Booking", new { area = "", id = b.Id, token = b.ReviewToken }),
                        _ => null
                    };

                    return new
                    {
                        id = b.Id,
                        chaletName = isArabic && b.Chalet != null ? b.Chalet.NameAr : (b.Chalet?.Name ?? ""),
                        checkInDate = b.CheckInDate.ToString("d/M/yyyy", CultureInfo.InvariantCulture),
                        status = b.Status.ToString(),
                        redirectUrl
                    };
                })
                .Where(r => r.redirectUrl != null)
                .ToList();

            return Json(new { bookings = result });
        }

        #endregion

        #region Manual Transfer

        /// <summary>GET: Combined payment instructions + receipt upload page for manual transfer bookings.</summary>
        [HttpGet]
        public async Task<IActionResult> ManualPayment(int id, string token)
        {
            if (string.IsNullOrEmpty(token))
                return Unauthorized();

            var booking = _unitOfWork.Booking.Get(
                b => b.Id == id && b.ReviewToken == token,
                includeProperties: "Chalet");

            if (booking == null)
            {
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar")
                    ? "الحجز غير موجود أو الرابط غير صالح."
                    : "Booking not found or invalid link.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            if (booking.PaymentMethod != PaymentMethod.ManualTransfer)
                return RedirectToAction("BookingConfirmation", new { id, token = booking.ConfirmationToken, area = "" });

            // If already submitted — show confirmation page
            if (booking.Status == BookingStatus.AwaitingPaymentVerification && !string.IsNullOrEmpty(booking.ConfirmationToken))
                return RedirectToAction("BookingConfirmation", new { id, token = booking.ConfirmationToken, area = "" });

            // If expired without uploading a receipt
            if (booking.Status == BookingStatus.Pending && booking.PendingExpiresAt < DateTime.UtcNow)
            {
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar")
                    ? "انتهت صلاحية رابط الدفع. يرجى إنشاء حجز جديد."
                    : "This payment link has expired. Please create a new booking.";
                return RedirectToAction("CreateBooking", new { area = "" });
            }

            var siteConfig = await _siteConfigService.GetConfigurationAsync();
            bool isArabic = CultureInfo.CurrentCulture.Name.StartsWith("ar");

            ViewBag.ManualPaymentInstructions = isArabic
                ? siteConfig.ManualPaymentInstructionsAr
                : siteConfig.ManualPaymentInstructions;

            var vm = BuildBookingVmFromDb(booking);
            return View(vm);
        }

        /// <summary>POST: Handles receipt file upload for manual transfer bookings.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitPaymentReceipt(int id, string token, IFormFile receipt)
        {
            bool isArabic = CultureInfo.CurrentCulture.Name.StartsWith("ar");

            var booking = _unitOfWork.Booking.Get(
                b => b.Id == id && b.ReviewToken == token,
                includeProperties: "Chalet");

            if (booking == null)
            {
                TempData["error"] = isArabic ? "الحجز غير موجود." : "Booking not found.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            if (booking.PaymentMethod != PaymentMethod.ManualTransfer ||
                booking.Status != BookingStatus.Pending ||
                booking.PendingExpiresAt < DateTime.UtcNow)
            {
                TempData["error"] = isArabic
                    ? "لا يمكن رفع الإيصال لهذا الحجز."
                    : "Cannot upload receipt for this booking.";
                return RedirectToAction("ManualPayment", new { id, token, area = "" });
            }

            // Validate file
            if (receipt == null || receipt.Length == 0)
            {
                TempData["error"] = isArabic ? "يرجى اختيار ملف الإيصال." : "Please select a receipt file.";
                return RedirectToAction("ManualPayment", new { id, token, area = "" });
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp", ".pdf" };
            var ext = Path.GetExtension(receipt.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext))
            {
                TempData["error"] = isArabic
                    ? "نوع الملف غير مدعوم. الأنواع المقبولة: JPG، PNG، WebP، PDF"
                    : "Unsupported file type. Accepted: JPG, PNG, WebP, PDF";
                return RedirectToAction("ManualPayment", new { id, token, area = "" });
            }

            if (receipt.Length > 5 * 1024 * 1024)
            {
                TempData["error"] = isArabic
                    ? "حجم الملف أكبر من الحد المسموح به (5 ميغابايت)."
                    : "File size exceeds the 5 MB limit.";
                return RedirectToAction("ManualPayment", new { id, token, area = "" });
            }

            // Save receipt file
            string receiptDir = Path.Combine(_webHostEnvironment.WebRootPath, "images", "paymentReceipts");
            Directory.CreateDirectory(receiptDir);
            string fileName = $"{Guid.NewGuid():N}{ext}";
            string filePath = Path.Combine(receiptDir, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
                await receipt.CopyToAsync(stream);

            // Update booking
            booking.PaymentReceiptUrl = $"/images/paymentReceipts/{fileName}";
            booking.Status = BookingStatus.AwaitingPaymentVerification;
            booking.PendingExpiresAt = null; // admin reviewing — no auto-cancel
            booking.ConfirmationToken = Guid.NewGuid().ToString("N");
            booking.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Booking.Update(booking);
            _unitOfWork.Save();

            // Notify admins via WhatsApp
            var siteConfig = await _siteConfigService.GetConfigurationAsync();
            if (siteConfig.IsWhatsAppEnabled)
            {
                var vm = new BookingVM { Booking = booking, Chalet = booking.Chalet };
                var placeholders = BuildBookingPlaceholders(vm);
                var adminMsg = await _whatsAppTemplateService.RenderBilingualAsync("ReceiptSubmittedAdmin", placeholders);
                var admins = await _userManager.Users
                    .Where(u => !string.IsNullOrEmpty(u.PhoneNumber))
                    .ToListAsync();
                foreach (var admin in admins)
                    _messageQueue.EnqueueWhatsApp(admin.PhoneNumber, adminMsg);
            }

            _logger.LogInformation("Receipt uploaded for booking {BookingId}, awaiting admin verification.", booking.Id);
            return Redirect($"/Booking/BookingConfirmation?id={booking.Id}&token={booking.ConfirmationToken}");
        }

        /// <summary>GET: Resets a rejected manual transfer so the guest can re-upload a receipt.</summary>
        [HttpGet]
        public IActionResult RetryPaymentReceipt(int id, string token)
        {
            bool isArabic = CultureInfo.CurrentCulture.Name.StartsWith("ar");

            var booking = _unitOfWork.Booking.Get(b => b.Id == id && b.ReviewToken == token);
            if (booking == null)
            {
                TempData["error"] = isArabic ? "الحجز غير موجود." : "Booking not found.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            if (booking.PaymentMethod != PaymentMethod.ManualTransfer ||
                booking.Status != BookingStatus.PaymentFailed)
            {
                TempData["error"] = isArabic
                    ? "لا يمكن إعادة رفع الإيصال لهذا الحجز."
                    : "Cannot retry receipt upload for this booking.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            // Reset for re-upload
            booking.Status = BookingStatus.Pending;
            booking.PendingExpiresAt = DateTime.UtcNow.AddHours(24);
            booking.PaymentReceiptUrl = null;
            booking.PaymentRejectionReason = null;
            booking.ConfirmationToken = null;
            booking.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Booking.Update(booking);
            _unitOfWork.Save();

            return RedirectToAction("ManualPayment", new { id, token, area = "" });
        }

        #endregion

        #region Download Receipt

        /// <summary>
        /// GET: /Booking/DownloadReceipt?id={id}&amp;token={confirmationToken}
        /// Returns a printable receipt page for confirmed/awaiting-verification bookings.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> DownloadReceipt(int id, string token)
        {
            if (string.IsNullOrEmpty(token))
                return Unauthorized();

            // Accept ConfirmationToken (confirmed bookings) OR ReviewToken (awaiting verification)
            var booking = _unitOfWork.Booking.Get(
                b => b.Id == id && (b.ConfirmationToken == token || b.ReviewToken == token),
                includeProperties: "Chalet");

            if (booking == null)
            {
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar")
                    ? "لم يتم العثور على الحجز."
                    : "Booking not found.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            // Only allow confirmed or awaiting-verification bookings
            if (booking.Status != BookingStatus.Confirmed &&
                booking.Status != BookingStatus.AwaitingPaymentVerification)
            {
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            var siteConfig = await _siteConfigService.GetConfigurationAsync();
            var vm = BuildBookingVmFromDb(booking);

            var pdfBytes = BookingReceiptPdfService.Generate(vm, siteConfig, CultureInfo.CurrentCulture);
            return File(pdfBytes, "application/pdf", $"receipt-{booking.Id}.pdf");
        }

        #endregion

        #region Helpers

        /// <summary>Moves an ID image from the temp folder to the permanent bookingIdImages folder.</summary>
        private void MoveIdImageFromTemp(Booking booking)
        {
            if (string.IsNullOrEmpty(booking.IdImageUrl) ||
                !booking.IdImageUrl.StartsWith("/temp/bookingIdImages/", StringComparison.OrdinalIgnoreCase))
                return;

            string wwwroot = _webHostEnvironment.WebRootPath;
            string srcRelative = booking.IdImageUrl.TrimStart('/');
            string srcFull = Path.Combine(wwwroot, srcRelative);
            if (!System.IO.File.Exists(srcFull)) return;

            string fileName = Path.GetFileName(srcRelative);
            if (!fileName.StartsWith("temp_")) return;

            string newFileName = fileName.Replace("temp_", "");
            string destDir = Path.Combine(wwwroot, "images", "bookingIdImages");
            Directory.CreateDirectory(destDir);
            string destFull = Path.Combine(destDir, newFileName);
            System.IO.File.Move(srcFull, destFull, overwrite: true);
            booking.IdImageUrl = $"/images/bookingIdImages/{newFileName}";
        }

        #endregion

        /// <summary>
        /// Calculates the initial (upfront) payment amount for partial payment bookings.
        /// Applies the percentage or fixed amount from SiteConfiguration, enforces security deposit floor, and caps at TotalPrice.
        /// </summary>
        private static decimal CalculateInitialPaymentAmount(decimal totalPrice, decimal securityDeposit, ChaletBooking.Core.Entities.SiteConfiguration config)
        {
            decimal initialAmount;
            if ((ChaletBooking.Core.Utilities.InitialPaymentType)config.InitialPaymentType == ChaletBooking.Core.Utilities.InitialPaymentType.Percentage)
                initialAmount = Math.Round(totalPrice * (config.InitialPaymentValue / 100m), 3);
            else
                initialAmount = config.InitialPaymentValue;

            if (config.InitialPaymentIncludesSecurityDeposit && initialAmount < securityDeposit)
                initialAmount = securityDeposit;

            return Math.Min(initialAmount, totalPrice);
        }
    }
}
