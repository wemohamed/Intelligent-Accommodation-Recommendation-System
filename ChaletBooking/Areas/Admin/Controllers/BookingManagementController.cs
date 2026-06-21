using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;
using ChaletBooking.Web.ViewModels;
using System.IO;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Models;
using System.Text.Json;
using ChaletBooking.Web.Utilities;
using ChaletBooking.Web.Services.Interface;
using static ChaletBooking.Web.Utilities.WebUtilities;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Identity;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class BookingManagementController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IBookingService _bookingService;
        private readonly SipgService _sipgService;
        private readonly ILogger<BookingManagementController> _logger;
        private readonly WebUtilities _webUtilities;
        private readonly WebUtilities.SmsalaSmsService _smsalaSmsService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWhatsAppTemplateService _whatsAppTemplateService;
        private readonly IReportExportService _reportService;
        private readonly IMessageQueueService _messageQueue;
        private readonly ISiteConfigurationService _siteConfigService;
        private readonly IAuditLogService _auditLog;
        private const int PAYMENT_TIMEOUT_MINUTES = 15;

        public BookingManagementController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment,
            IBookingService bookingService, ILogger<BookingManagementController> logger,
            WebUtilities webUtilities, WebUtilities.SmsalaSmsService smsalaSmsService, SipgService sipgService,
            UserManager<IdentityUser> userManager, IWhatsAppTemplateService whatsAppTemplateService,
            IReportExportService reportService, IMessageQueueService messageQueue,
            ISiteConfigurationService siteConfigService, IAuditLogService auditLog)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _bookingService = bookingService;
            _logger = logger;
            _webUtilities = webUtilities;
            _smsalaSmsService = smsalaSmsService;
            _sipgService = sipgService;
            _userManager = userManager;
            _whatsAppTemplateService = whatsAppTemplateService;
            _reportService = reportService;
            _messageQueue = messageQueue;
            _siteConfigService = siteConfigService;
            _auditLog = auditLog;
        }

        /// <summary>
        /// GET: /Admin/BookingManagement/Index
        /// Lists all bookings for admin management with sorting and filtering options
        /// </summary>
        public IActionResult Index(string statusFilter = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var viewModel = new BookingManagementVM
            {
                Bookings = new List<Booking>(), // Empty list for initial render
                StatusOptions = new List<SelectListItem>
                {
                    new SelectListItem { Value = BookingStatus.Pending.ToString(),                     Text = "Pending" },
                    new SelectListItem { Value = BookingStatus.Confirmed.ToString(),                   Text = "Confirmed" },
                    new SelectListItem { Value = BookingStatus.AwaitingPaymentVerification.ToString(), Text = "Awaiting Verification" },
                    new SelectListItem { Value = BookingStatus.Completed.ToString(),                   Text = "Completed" },
                    new SelectListItem { Value = BookingStatus.Cancelled.ToString(),                   Text = "Cancelled" },
                    new SelectListItem { Value = BookingStatus.PaymentFailed.ToString(),               Text = "Payment Failed" },
                },
                SelectedStatus = statusFilter,
                StartDate = startDate,
                EndDate = endDate,
                PendingReceiptReviews = _unitOfWork.Booking
                    .GetAll(b => b.Status == BookingStatus.AwaitingPaymentVerification).Count()
            };

            _logger.LogInformation("Admin loaded booking management page");
            return View(viewModel);
        }

        /// <summary>
        /// GET: /Admin/BookingManagement/Details/{id}
        /// Shows detailed information about a specific booking
        /// </summary>
        [Route("Admin/BookingManagement/Details")]
        public IActionResult Details(int bookingId)
        {
            var booking = _unitOfWork.Booking.Get(
                b => b.Id == bookingId,
                includeProperties: "Chalet",
                tracked: false
            );

            if (booking == null)
            {
                _logger.LogWarning("Admin attempted to view non-existent booking ID: {BookingId}", bookingId);
                return NotFound();
            }

            booking.CreatedAt = ConvertToOmanTime(booking.CreatedAt);
            if (booking.UpdatedAt.HasValue)
            {
                booking.UpdatedAt = ConvertToOmanTime(booking.UpdatedAt.Value);
            }

            // Fetch payment information
            var payment = _unitOfWork.Payment
                .GetAll(p => p.BookingId == bookingId)
                .FirstOrDefault(p => p.PaymentStatus == "Success")
                ?? _unitOfWork.Payment
                .GetAll(p => p.BookingId == bookingId)
                .OrderByDescending(p => p.CreatedAt)
                .FirstOrDefault();

            var vm = new BookingDetailsVM
            {
                Booking = booking,
                Payment = payment,
                MealSelection = BuildMealSelectionForAdmin(booking),
                AuditLogs = _auditLog.GetLogs("Booking", bookingId)
            };

            _logger.LogInformation("Admin viewed details for booking ID: {BookingId}", bookingId);
            return View(vm);
        }

        /// <summary>
        /// POST: /Admin/BookingManagement/ResendWhatsAppConfirmation
        /// Resends WhatsApp confirmation message to the guest
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendWhatsAppConfirmation(int bookingId)
        {
            try
            {
                var bookingWithDetails = _unitOfWork.Booking.Get(
                    b => b.Id == bookingId,
                    tracked: false,
                    splitQuery: true,
                    b => b.Chalet,
                    b => b.BookingMealSelections,
                    b => b.BookingAddOnSelections
                );

                if (bookingWithDetails == null)
                {
                    _logger.LogWarning("Admin attempted to resend WhatsApp for non-existent booking ID: {BookingId}", bookingId);
                    return Json(new { success = false, message = "Booking not found." });
                }

                var vm = new BookingVM
                {
                    Booking = bookingWithDetails,
                    Chalet = bookingWithDetails.Chalet
                };
                vm.MealSelection = BuildMealSelectionForAdmin(bookingWithDetails);

                var resendConfig = await _siteConfigService.GetConfigurationAsync();
                if (!resendConfig.IsWhatsAppEnabled)
                {
                    return Json(new { success = false, message = "WhatsApp messaging is currently disabled." });
                }

                var messageBody = await _whatsAppTemplateService.RenderBilingualAsync("BookingConfirmation", BuildBookingPlaceholders(vm));
                _messageQueue.EnqueueWhatsApp(bookingWithDetails.GuestPhone, messageBody);

                _logger.LogInformation("Admin resent WhatsApp confirmation for booking ID: {BookingId} to {Phone}",
                    bookingId, bookingWithDetails.GuestPhone);

                return Json(new { success = true, message = "WhatsApp confirmation message sent successfully!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending WhatsApp confirmation for booking ID: {BookingId}", bookingId);
                return Json(new { success = false, message = "Failed to send WhatsApp message. Please try again." });
            }
        }

        /// <summary>
        /// GET: /Admin/BookingManagement/ManualBooking
        /// Creates a new booking through the admin interface
        /// </summary>
        public IActionResult ManualBooking(int? chaletId)
        {
            try
            {
                // Run cleanup for expired pending bookings
                _bookingService.CleanupExpiredBookings();

                // Initialize the booking view model
                var bookingVM = new BookingVM
                {
                    Booking = new Booking
                    {
                        CheckInDate = DateTime.Today,
                        CheckOutDate = DateTime.Today.AddDays(1),
                        Status = BookingStatus.Confirmed, // Admin bookings are confirmed by default
                        CreatedAt = DateTime.UtcNow,
                        AgreeToTerms = true // Auto-agree for admin bookings
                    },
                    Chalet = new Chalet(),
                    DinnerOptions = new List<DinnerOption>(),
                    IsAdminBooking = true,
                    Discount = 0 // Default for new bookings
                };

                // Handle preselected chalet if provided
                if (chaletId.HasValue)
                {
                    var chalet = _unitOfWork.Chalet.Get(c => c.Id == chaletId.Value, tracked: false);
                    if (chalet == null)
                    {
                        _logger.LogWarning("Chalet with ID {ChaletId} not found for admin manual booking.", chaletId.Value);
                        return NotFound("Chalet not found.");
                    }
                    bookingVM.Chalet = chalet;
                    var _isArabicPresel = CultureInfo.CurrentCulture.Name.StartsWith("ar");
                    bookingVM.PreselectedChaletName = _isArabicPresel ? chalet.NameAr : chalet.Name;
                    bookingVM.Booking.SecurityDepositAmount = chalet.SecurityDepositAmount;
                }
                else
                {
                    // Populate chalet dropdown if no chalet is preselected
                    var _isArabic = CultureInfo.CurrentCulture.Name.StartsWith("ar");
                    var chalets = _unitOfWork.Chalet.GetAll(tracked: false);
                    bookingVM.ChaletList = chalets.Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = _isArabic ? c.NameAr : c.Name
                    }).ToList();
                }

                ViewBag.MealSelection = BuildEmptyMealSelectionForAdmin();

                _logger.LogInformation("Admin initialized new manual booking. Chalet ID: {ChaletId}", chaletId);
                return View(bookingVM);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred in ManualBooking GET action. ChaletId: {ChaletId}", chaletId);
                return View("Error", new ErrorViewModel { });
            }
        }

        /// <summary>
        /// POST: /Admin/BookingManagement/ManualBooking
        /// Processes the admin manual booking form submission
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManualBookingAsync(BookingVM model, IFormFile? idImage, string action)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    // Keep the existing ID image if it exists and no new one was uploaded
                    if (model.Booking.IdImageUrl != null && idImage == null)
                    {
                        // Preserve the existing image URL
                    }
                    PopulateViewModelCollections(model);
                    ViewBag.MealSelection = BuildEmptyMealSelectionForAdmin();
                    return View(model);
                }

                if (idImage != null)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                    var extension = Path.GetExtension(idImage.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("Booking.IdImageUrl", "Invalid file type. Allowed types: JPEG, PNG, WebP.");
                        PopulateViewModelCollections(model);
                        ViewBag.MealSelection = BuildEmptyMealSelectionForAdmin();
                        return View(model);
                    }
                    if (idImage.Length > (5 * 1024 * 1024))
                    {
                        ModelState.AddModelError("Booking.IdImageUrl", "File size exceeds the 5MB limit.");
                        PopulateViewModelCollections(model);
                        ViewBag.MealSelection = BuildEmptyMealSelectionForAdmin();
                        return View(model);
                    }
                    // Save the ID image to permanent storage
                    string wwwrootPath = _webHostEnvironment.WebRootPath;
                    string folder = Path.Combine(wwwrootPath, "images", "bookingIdImages");
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }
                    string fileName = $"{Guid.NewGuid()}{extension}";
                    string filePath = Path.Combine(folder, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        idImage.CopyTo(fileStream);
                    }
                    model.Booking.IdImageUrl = $"/images/bookingIdImages/{fileName}";
                }
                // If no image is uploaded and there's no existing image, simply leave IdImageUrl as null

                model.Booking.ChaletId = model.Chalet.Id;

                // Retrieve chalet for pricing and time-aware conflict detection
                var chalet = _unitOfWork.Chalet.Get(
                    c => c.Id == model.Chalet.Id,
                    includeProperties: "PriceAdjustments",
                    tracked: false);

                // For evening slot bookings, reconstruct CheckIn/CheckOut times from chalet config
                // using only the submitted date part — JS may submit date-only strings
                if (model.Booking.BookingMode == BookingMode.EveningSlot
                    && chalet?.EveningSlotStart.HasValue == true
                    && chalet?.EveningSlotEnd.HasValue == true)
                {
                    var slotDate = model.Booking.CheckInDate.Date;
                    model.Booking.CheckInDate = slotDate + chalet.EveningSlotStart.Value.ToTimeSpan();
                    model.Booking.CheckOutDate = slotDate + chalet.EveningSlotEnd.Value.ToTimeSpan();
                }

                // For full-day bookings, checkout must be on a later day than checkin
                if (model.Booking.BookingMode != BookingMode.EveningSlot
                    && model.Booking.CheckOutDate <= model.Booking.CheckInDate)
                {
                    ModelState.AddModelError("", "Check-out date must be after the check-in date.");
                    PopulateViewModelCollections(model);
                    ViewBag.MealSelection = BuildEmptyMealSelectionForAdmin();
                    return View(model);
                }

                // Time-range-aware conflict detection
                var conflictCandidates = _unitOfWork.Booking.GetAll(b =>
                    b.ChaletId == model.Chalet.Id &&
                    b.Status != BookingStatus.Cancelled)
                    .ToList();

                if (chalet != null && HasTimeConflict(model.Booking, conflictCandidates, chalet))
                {
                    ModelState.AddModelError("", "The selected date range is not available. Please adjust your check-in or check-out dates.");
                    PopulateViewModelCollections(model);
                    ViewBag.MealSelection = BuildEmptyMealSelectionForAdmin();
                    return View(model);
                }

                if (chalet == null)
                {
                    ModelState.AddModelError("", "Chalet not found.");
                    ViewBag.MealSelection = BuildEmptyMealSelectionForAdmin();
                    PopulateViewModelCollections(model);
                    return View(model);
                }
                model.Chalet = chalet;
                model.Booking.SecurityDepositAmount = model.Booking.BookingMode == BookingMode.EveningSlot
                    ? (chalet.EveningSlotSecurityDeposit ?? chalet.SecurityDepositAmount)
                    : chalet.SecurityDepositAmount;

                // NEW: Handle Meal Selection System
                if (model.MealSelection != null && model.MealSelection.UseNewMealSystem)
                {
                    model.Booking.BookingMealSelections = new List<BookingMealSelection>();
                    model.Booking.BookingAddOnSelections = new List<BookingAddOnSelection>();

                    foreach (var dailySelection in model.MealSelection.DailySelections)
                    {
                        // Add meal selections (breakfast/dinner)
                        if (dailySelection.SelectedBreakfastId.HasValue || dailySelection.SelectedDinnerId.HasValue)
                        {
                            model.Booking.BookingMealSelections.Add(new BookingMealSelection
                            {
                                Date = dailySelection.Date,
                                BreakfastTypeId = dailySelection.SelectedBreakfastId,
                                DinnerTypeId = dailySelection.SelectedDinnerId
                            });
                        }

                        // Add add-on selections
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

                // Calculate the total price
                decimal rawTotal = CalculateTotalPrice(
                    model.Booking,
                    chalet,
                    model.DinnerOptions?.Where(d => d.PlateCount > 0).ToList()
                        ?? new List<DinnerOption>(),
                    model.MealSelection);

                decimal dinnerTotal = model.DinnerOptions?
                    .Where(d => d.PlateCount > 0)
                    .Sum(d => d.Price * d.PlateCount)
                    ?? 0m;

                // Calculate meal selection total
                decimal mealSelectionTotal = 0m;
                if (model.MealSelection != null && model.MealSelection.UseNewMealSystem)
                {
                    foreach (var dailySelection in model.MealSelection.DailySelections)
                    {
                        if (dailySelection.SelectedBreakfastId.HasValue)
                        {
                            var breakfast = _unitOfWork.MealType.Get(m => m.Id == dailySelection.SelectedBreakfastId.Value);
                            if (breakfast != null) mealSelectionTotal += breakfast.Price;
                        }
                        if (dailySelection.SelectedDinnerId.HasValue)
                        {
                            var dinner = _unitOfWork.MealType.Get(m => m.Id == dailySelection.SelectedDinnerId.Value);
                            if (dinner != null) mealSelectionTotal += dinner.Price;
                        }
                        if (dailySelection.SelectedAddOns != null)
                        {
                            foreach (var addon in dailySelection.SelectedAddOns)
                            {
                                var dbAddOn = _unitOfWork.AddOn.Get(a => a.Id == addon.AddOnId);
                                if (dbAddOn != null) mealSelectionTotal += dbAddOn.Price * addon.Quantity;
                            }
                        }
                    }
                }

                decimal chaletPortion = rawTotal - dinnerTotal - mealSelectionTotal;
                decimal pct = model.Discount.GetValueOrDefault() / 100m;
                decimal chaletDiscount = chaletPortion * pct;
                decimal chaletAfter = chaletPortion - chaletDiscount;

                // Calculate base total (before security deposit)
                decimal baseTotal = chaletAfter + dinnerTotal + mealSelectionTotal;

                // Add security deposit if included
                decimal securityDepositToAdd = model.IncludeSecurityDeposit ? model.Booking.SecurityDepositAmount : 0m;

                // Check if admin is overriding the price
                if (model.OverridePricing && model.OverriddenTotalPrice.HasValue)
                {
                    // Use overridden price (still add security deposit if included)
                    model.Booking.TotalPrice = model.OverriddenTotalPrice.Value + securityDepositToAdd;

                    model.Booking.WasOverridden = true;
                    model.Booking.OverriddenBasePrice = model.OverriddenTotalPrice.Value;
                    // Log the override for audit purposes
                    _logger.LogInformation(
                        "Admin overrode booking price. Original: {Original}, Override: {Override}, Security: {Security}, Final: {Final}",
                        baseTotal, model.OverriddenTotalPrice.Value, securityDepositToAdd, model.Booking.TotalPrice);
                }
                else
                {
                    // Use calculated price
                    model.Booking.TotalPrice = baseTotal + securityDepositToAdd;
                    model.Booking.WasOverridden = false;
                    model.Booking.OverriddenBasePrice = null;
                }

                // Store the actual security deposit amount being charged
                model.Booking.SecurityDepositAmount = securityDepositToAdd;
                model.Booking.Discount = model.Discount; // in percentage
                model.Booking.ChaletBasePrice = chaletPortion;
                model.Booking.MealsTotal = dinnerTotal + mealSelectionTotal;

                model.Booking.CreatedAt = DateTime.UtcNow;
                model.Booking.AgreeToTerms = true; // Auto-agree for admin bookings
                model.Booking.IsManual = true;

                // Handle the action
                if (action == "confirmWithoutPayment")
                {
                    model.Booking.PaymentMethod = PaymentMethod.CashOnArrival;
                    model.Booking.Status = BookingStatus.Confirmed;
                    model.Booking.TotalPaid = 0; // Cash collected on arrival

                    // Partial payment for admin manual bookings
                    if (model.IsPartialPayment)
                    {
                        var manualPartialConfig = await _siteConfigService.GetConfigurationAsync();
                        if (manualPartialConfig.IsInitialPaymentEnabled)
                        {
                            decimal initAmt = CalculateInitialPaymentAmount(model.Booking.TotalPrice, model.Booking.SecurityDepositAmount, manualPartialConfig);
                            model.Booking.IsPartialPayment = true;
                            model.Booking.InitialPaymentAmount = initAmt;
                            model.Booking.RemainingBalance = model.Booking.TotalPrice - initAmt;
                        }
                    }
                    else
                    {
                        model.Booking.IsPartialPayment = false;
                        model.Booking.InitialPaymentAmount = model.Booking.TotalPrice;
                        model.Booking.RemainingBalance = 0;
                    }

                    _unitOfWork.Booking.Add(model.Booking);
                    _unitOfWork.Save();

                    _auditLog.Log("Booking", model.Booking.Id, "Created", "Manual booking created");

                    // When preparing notifications after successful booking creation
                    var bookingWithDetails = _unitOfWork.Booking.Get(
                        b => b.Id == model.Booking.Id,
                        tracked: false,
                        splitQuery: true,
                        b => b.Chalet,
                        b => b.BookingMealSelections,
                        b => b.BookingAddOnSelections
                    );

                    var vm = new BookingVM
                    {
                        Booking = bookingWithDetails,
                        Chalet = bookingWithDetails.Chalet
                    };
                    vm.MealSelection = BuildMealSelectionForAdmin(bookingWithDetails);

                    var manualConfig = await _siteConfigService.GetConfigurationAsync();

                    // Send WhatsApp confirmation to guest
                    if (manualConfig.IsWhatsAppEnabled)
                    {
                        var placeholders = BuildBookingPlaceholders(vm);
                        var messageBody = await _whatsAppTemplateService.RenderBilingualAsync("BookingConfirmation", placeholders);

                        // Send notification to chef if meals were selected
                        var contactInfo = _unitOfWork.ContactInfo.GetAll().FirstOrDefault();
                        if (contactInfo?.ChefPhone != null)
                        {
                            bool hasMeals = (vm.MealSelection?.DailySelections?.Any(d =>
                                d.SelectedBreakfastId.HasValue ||
                                d.SelectedDinnerId.HasValue ||
                                (d.SelectedAddOns?.Any(a => a.Quantity > 0) ?? false)) ?? false) ||
                                (vm.DinnerOptions?.Any(d => d.PlateCount > 0) ?? false);

                            if (hasMeals)
                            {
                                var chefMessage = await _whatsAppTemplateService.RenderBilingualAsync("ChefNotification", BuildBookingPlaceholders(vm));
                                _messageQueue.EnqueueWhatsApp(contactInfo.ChefPhone, chefMessage);
                            }
                        }

                        // Send notification to admin
                        var adminPlaceholders = BuildBookingPlaceholders(vm);
                        adminPlaceholders["ActionTypeAr"] = "إنشاء";
                        adminPlaceholders["ActionTypeEn"] = "Created";
                        var adminMessage = await _whatsAppTemplateService.RenderBilingualAsync("AdminNotification", adminPlaceholders);
                        var AdminsWithPhones = await _userManager.Users
                            .Where(u => !string.IsNullOrEmpty(u.PhoneNumber))
                            .ToListAsync();
                        if (AdminsWithPhones.Any())
                        {
                            foreach (var user in AdminsWithPhones)
                            {
                                _messageQueue.EnqueueWhatsApp(user.PhoneNumber, adminMessage);
                            }
                        }
                    }

                    // Send gate code via SMS
                    if (manualConfig.IsSmsEnabled)
                    {
                        var gateCommandService = new WebUtilities.GateCommandService(_unitOfWork);
                        var gateCommand = gateCommandService.GenerateGateCommand(
                            model.Booking.GuestPhone,
                            model.Booking.CheckInDate,
                            model.Booking.CheckOutDate,
                            model.Chalet.Id
                        );

                        var debugInfo = new Dictionary<string, object>();
                        debugInfo["START"] = "SMS Process Started";
                        debugInfo["GateCommand"] = gateCommand ?? "NULL";
                        debugInfo["PhoneNumber"] = "96877006690";
                        debugInfo["Timestamp"] = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

                        bool isSmsSent = false;
                        try
                        {
                            isSmsSent = await _webUtilities.SendSmsCommandAsyncWithDebug("96877006690", $"Your Gate Opening code is: {gateCommand}", debugInfo);
                            debugInfo["SMS_RESULT"] = isSmsSent ? "TRUE" : "FALSE";
                        }
                        catch (Exception ex)
                        {
                            debugInfo["EXCEPTION"] = ex.Message;
                            debugInfo["STACK"] = ex.StackTrace;
                        }

                        var debugLines = new List<string>();
                        foreach (var kvp in debugInfo)
                        {
                            debugLines.Add($"{kvp.Key} = {kvp.Value}");
                        }

                        TempData["debug_details"] = string.Join("\n", debugLines);
                        TempData.Keep("debug_details");

                        if (isSmsSent)
                        {
                            TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم إنشاء الحجز وإرسال الرسالة!" : "Booking created and SMS sent!";
                            TempData.Keep("success");
                        }
                        else
                        {
                            TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم إنشاء الحجز لكن فشل إرسال الرسالة!" : "Booking created but SMS FAILED!";
                            TempData.Keep("error");
                        }
                    }

                    _logger.LogInformation("Admin created manual booking. Booking ID: {BookingId}", model.Booking.Id);
                    TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم إنشاء الحجز بنجاح!" : "Booking created successfully!";
                    return RedirectToAction(nameof(Details), new { bookingId = model.Booking.Id });
                }
                else if (action == "confirmAndSendLink")
                {
                    model.Booking.Status = BookingStatus.PaymentPending;
                    model.Booking.ReviewToken = Guid.NewGuid().ToString("N");
                    model.Booking.PaymentTokenExpiresAt = DateTime.UtcNow.AddMinutes(PAYMENT_TIMEOUT_MINUTES);
                    // Cancel booking to free time if payment was not done in PAYMENT_TIMEOUT_MINUTES
                    model.Booking.PendingExpiresAt = DateTime.UtcNow.AddMinutes(PAYMENT_TIMEOUT_MINUTES);
                    _unitOfWork.Booking.Add(model.Booking);
                    _unitOfWork.Save();

                    // Generate and send payment link
                    string paymentLink = Url.Action("InitiatePayment", "Booking", new { area = "", token = model.Booking.ReviewToken }, Request.Scheme);
                    var linkConfig = await _siteConfigService.GetConfigurationAsync();
                    if (linkConfig.IsWhatsAppEnabled)
                    {
                        var messageBody = await _whatsAppTemplateService.RenderBilingualAsync("PaymentLink", new Dictionary<string, string>
                        {
                            { "PaymentLink", paymentLink }
                        });
                        _messageQueue.EnqueueWhatsApp(model.Booking.GuestPhone, messageBody);
                    }

                    TempData["Success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم إنشاء الحجز وإرسال رابط الدفع للضيف!" : "Booking created and payment link sent to guest!";
                    return RedirectToAction(nameof(Details), new { bookingId = model.Booking.Id });
                }
                else if (action == "confirmAndPay")
                {
                    model.Booking.Status = BookingStatus.PaymentProcessing;
                    // Cancel booking to free time if payment was not done in PAYMENT_TIMEOUT_MINUTES
                    model.Booking.PendingExpiresAt = DateTime.UtcNow.AddMinutes(PAYMENT_TIMEOUT_MINUTES);
                    _unitOfWork.Booking.Add(model.Booking);
                    _unitOfWork.Save();
                    return RedirectToAction("AdminProcessPayment", new { id = model.Booking.Id });
                }
                else
                {
                    ModelState.AddModelError("", "Invalid action.");
                    ViewBag.MealSelection = BuildEmptyMealSelectionForAdmin();
                    PopulateViewModelCollections(model);
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in ManualBooking POST action.");
                ModelState.AddModelError("", "An unexpected error occurred while processing the booking. Please try again later.");
                ViewBag.MealSelection = BuildEmptyMealSelectionForAdmin();
                PopulateViewModelCollections(model);
                return View(model);
            }
        }

        /// <summary>
        /// GET: /Admin/BookingManagement/ModifyBooking/{id}
        /// Allows admins to edit existing bookings
        /// </summary>
        public IActionResult ModifyBooking(int bookingId)
        {
            try
            {
                var booking = _unitOfWork.Booking.Get(
                    b => b.Id == bookingId,
                    includeProperties: "Chalet"
                );

                if (booking == null)
                {
                    _logger.LogWarning("Admin attempted to modify non-existent booking ID: {BookingId}", bookingId);
                    return NotFound();
                }

                // Create the view model
                var bookingVM = new BookingVM
                {
                    Booking = booking,
                    Chalet = booking.Chalet,
                    PreselectedChaletName = CultureInfo.CurrentCulture.Name.StartsWith("ar") && !string.IsNullOrEmpty(booking.Chalet.NameAr)
                        ? booking.Chalet.NameAr : booking.Chalet.Name,
                    IsAdminBooking = true,
                    Discount = booking.Discount ?? 0,

                    OverridePricing = booking.WasOverridden,
                    OverriddenTotalPrice = booking.OverriddenBasePrice ?? null,
                    IncludeSecurityDeposit = booking.SecurityDepositAmount > 0
                };

                ViewBag.MealSelection = BuildMealSelectionForAdminModify(booking);

                // to populate the ChaletList and other collections
                PopulateViewModelCollections(bookingVM);

                _logger.LogInformation("Admin loaded booking for modification. Booking ID: {BookingId}", bookingId);
                return View(bookingVM);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred in ModifyBooking GET action. BookingId: {BookingId}", bookingId);
                return View("Error", new ErrorViewModel { });
            }
        }

        /// <summary>
        /// POST: /Admin/BookingManagement/ModifyBooking
        /// Processes the booking modification form with enhanced pricing logic
        /// OPTIMIZED VERSION
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ModifyBookingAsync(BookingVM model,
            IFormFile? idImage, string action, bool sendGuestNotifications = true)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    PopulateViewModelCollections(model);
                    return View(model);
                }
                bool skipGeneralUpdateMessage = false;

                // Single query with all needed data
                var existingBooking = _unitOfWork.Booking.Get(
                    b => b.Id == model.Booking.Id,
                    includeProperties: "Chalet,Chalet.PriceAdjustments,BookingMealSelections,BookingAddOnSelections"
                );
                if (existingBooking == null)
                {
                    return NotFound();
                }

                // Handle ID image update
                if (idImage != null)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                    var extension = Path.GetExtension(idImage.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("Booking.IdImageUrl", "Invalid file type. Allowed types: JPEG, PNG, WebP.");
                        PopulateViewModelCollections(model);
                        ViewBag.MealSelection = BuildMealSelectionForAdmin(existingBooking);
                        return View(model);
                    }
                    if (idImage.Length > (5 * 1024 * 1024))
                    {
                        ModelState.AddModelError("Booking.IdImageUrl", "File size exceeds the 5MB limit.");
                        PopulateViewModelCollections(model);
                        ViewBag.MealSelection = BuildMealSelectionForAdmin(existingBooking);
                        return View(model);
                    }

                    // Delete old image
                    if (!string.IsNullOrEmpty(existingBooking.IdImageUrl))
                    {
                        var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath,
                            existingBooking.IdImageUrl.TrimStart('/').Replace('/', '\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    // Save new image
                    string wwwrootPath = _webHostEnvironment.WebRootPath;
                    string folder = Path.Combine(wwwrootPath, "images", "bookingIdImages");
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }
                    string fileName = $"{Guid.NewGuid()}{extension}";
                    string filePath = Path.Combine(folder, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        idImage.CopyTo(fileStream);
                    }
                    existingBooking.IdImageUrl = $"/images/bookingIdImages/{fileName}";
                }

                // Handle date/mode changes
                bool datesChanged = existingBooking.CheckInDate != model.Booking.CheckInDate
                    || existingBooking.CheckOutDate != model.Booking.CheckOutDate
                    || existingBooking.BookingMode != model.Booking.BookingMode;

                if (datesChanged)
                {
                    // Load chalet for time-aware conflict detection (needed early for evening slot time reconstruction)
                    var chaletForConflict = _unitOfWork.Chalet.Get(c => c.Id == model.Booking.ChaletId, tracked: false);
                    if (chaletForConflict == null)
                    {
                        ModelState.AddModelError("", "Selected chalet not found.");
                        PopulateViewModelCollections(model);
                        ViewBag.MealSelection = BuildMealSelectionForAdmin(existingBooking);
                        return View(model);
                    }

                    // For evening slot bookings, reconstruct CheckIn/CheckOut times from chalet config
                    // using only the submitted date part — JS may submit date-only strings
                    if (model.Booking.BookingMode == BookingMode.EveningSlot
                        && chaletForConflict.EveningSlotStart.HasValue
                        && chaletForConflict.EveningSlotEnd.HasValue)
                    {
                        var slotDate = model.Booking.CheckInDate.Date;
                        model.Booking.CheckInDate = slotDate + chaletForConflict.EveningSlotStart.Value.ToTimeSpan();
                        model.Booking.CheckOutDate = slotDate + chaletForConflict.EveningSlotEnd.Value.ToTimeSpan();
                    }

                    // For full-day bookings, checkout must be on a later day than checkin
                    if (model.Booking.BookingMode != BookingMode.EveningSlot
                        && model.Booking.CheckOutDate <= model.Booking.CheckInDate)
                    {
                        ModelState.AddModelError("", "Check-out date must be after the check-in date.");
                        PopulateViewModelCollections(model);
                        ViewBag.MealSelection = BuildMealSelectionForAdmin(existingBooking);
                        return View(model);
                    }

                    var proposed = new Booking
                    {
                        CheckInDate = model.Booking.CheckInDate,
                        CheckOutDate = model.Booking.CheckOutDate,
                        BookingMode = model.Booking.BookingMode
                    };

                    var candidates = _unitOfWork.Booking.GetAll(
                        b => b.Id != model.Booking.Id &&
                             b.ChaletId == model.Booking.ChaletId &&
                             b.Status != BookingStatus.Cancelled,
                        includeProperties: "Chalet"
                    ).ToList();

                    if (HasTimeConflict(proposed, candidates, chaletForConflict))
                    {
                        ModelState.AddModelError("", "The selected date range conflicts with another booking.");
                        PopulateViewModelCollections(model);
                        ViewBag.MealSelection = BuildMealSelectionForAdmin(existingBooking);
                        return View(model);
                    }

                    existingBooking.CheckInDate = model.Booking.CheckInDate;
                    existingBooking.CheckOutDate = model.Booking.CheckOutDate;
                    existingBooking.BookingMode = model.Booking.BookingMode;
                }

                // Update booking details
                existingBooking.GuestName = model.Booking.GuestName;
                existingBooking.GuestEmail = model.Booking.GuestEmail;
                existingBooking.GuestPhone = model.Booking.GuestPhone;
                existingBooking.NumberOfGuests = model.Booking.NumberOfGuests;
                existingBooking.IdNumber = model.Booking.IdNumber;
                existingBooking.UpdatedAt = DateTime.UtcNow;
                existingBooking.Discount = model.Discount;
                existingBooking.AdminNotes = model.Booking.AdminNotes;

                // Clear existing selections (already loaded, no need to query again)
                existingBooking.BookingMealSelections?.Clear();
                existingBooking.BookingAddOnSelections?.Clear();

                // Pre-fetch meal and add-on prices
                Dictionary<int, decimal> mealTypePrices = new Dictionary<int, decimal>();
                Dictionary<int, decimal> addOnPrices = new Dictionary<int, decimal>();

                if (model.MealSelection != null && model.MealSelection.UseNewMealSystem)
                {
                    var allMealTypeIds = model.MealSelection.DailySelections
                        .SelectMany(d => new[] { d.SelectedBreakfastId, d.SelectedDinnerId })
                        .Where(id => id.HasValue)
                        .Select(id => id.Value)
                        .Distinct()
                        .ToList();

                    if (allMealTypeIds.Any())
                    {
                        var mealTypes = _unitOfWork.MealType.GetAll(m => allMealTypeIds.Contains(m.Id)).ToList();
                        mealTypePrices = mealTypes.ToDictionary(m => m.Id, m => m.Price);
                    }

                    var allAddOnIds = model.MealSelection.DailySelections
                        .Where(d => d.SelectedAddOns != null)
                        .SelectMany(d => d.SelectedAddOns)
                        .Where(a => a.Quantity > 0)
                        .Select(a => a.AddOnId)
                        .Distinct()
                        .ToList();

                    if (allAddOnIds.Any())
                    {
                        var addOns = _unitOfWork.AddOn.GetAll(a => allAddOnIds.Contains(a.Id)).ToList();
                        addOnPrices = addOns.ToDictionary(a => a.Id, a => a.Price);
                    }
                }

                // Add updated meal selections
                if (model.MealSelection != null && model.MealSelection.UseNewMealSystem)
                {
                    existingBooking.BookingMealSelections = new List<BookingMealSelection>();
                    existingBooking.BookingAddOnSelections = new List<BookingAddOnSelection>();

                    foreach (var dailySelection in model.MealSelection.DailySelections)
                    {
                        if (dailySelection.SelectedBreakfastId.HasValue || dailySelection.SelectedDinnerId.HasValue)
                        {
                            existingBooking.BookingMealSelections.Add(new BookingMealSelection
                            {
                                BookingId = existingBooking.Id,
                                Date = dailySelection.Date,
                                BreakfastTypeId = dailySelection.SelectedBreakfastId,
                                DinnerTypeId = dailySelection.SelectedDinnerId
                            });
                        }

                        if (dailySelection.SelectedAddOns != null)
                        {
                            foreach (var addon in dailySelection.SelectedAddOns.Where(a => a.Quantity > 0))
                            {
                                if (addOnPrices.ContainsKey(addon.AddOnId))
                                {
                                    existingBooking.BookingAddOnSelections.Add(new BookingAddOnSelection
                                    {
                                        BookingId = existingBooking.Id,
                                        AddOnId = addon.AddOnId,
                                        Quantity = addon.Quantity,
                                        Date = dailySelection.Date
                                    });
                                }
                            }
                        }
                    }
                }

                decimal previousTotal = existingBooking.TotalPrice;
                var chalet = existingBooking.Chalet; // Already loaded

                // Calculate pricing
                decimal rawTotal = CalculateTotalPrice(
                    existingBooking,
                    chalet,
                    model.DinnerOptions?.Where(d => d.PlateCount > 0).ToList() ?? new List<DinnerOption>(),
                    model.MealSelection);

                decimal dinnerTotal = model.DinnerOptions?
                    .Where(d => d.PlateCount > 0)
                    .Sum(d => d.Price * d.PlateCount) ?? 0m;

                decimal mealSelectionTotal = 0m;
                if (model.MealSelection != null && model.MealSelection.UseNewMealSystem)
                {
                    foreach (var dailySelection in model.MealSelection.DailySelections)
                    {
                        if (dailySelection.SelectedBreakfastId.HasValue &&
                            mealTypePrices.TryGetValue(dailySelection.SelectedBreakfastId.Value, out var breakfastPrice))
                        {
                            mealSelectionTotal += breakfastPrice;
                        }
                        if (dailySelection.SelectedDinnerId.HasValue &&
                            mealTypePrices.TryGetValue(dailySelection.SelectedDinnerId.Value, out var dinnerPrice))
                        {
                            mealSelectionTotal += dinnerPrice;
                        }
                        if (dailySelection.SelectedAddOns != null)
                        {
                            foreach (var addon in dailySelection.SelectedAddOns)
                            {
                                if (addOnPrices.TryGetValue(addon.AddOnId, out var addOnPrice))
                                {
                                    mealSelectionTotal += addOnPrice * addon.Quantity;
                                }
                            }
                        }
                    }
                }

                decimal chaletPortion = rawTotal - dinnerTotal - mealSelectionTotal;
                decimal pct = model.Discount.GetValueOrDefault() / 100m;
                decimal chaletDiscount = chaletPortion * pct;
                decimal chaletAfter = chaletPortion - chaletDiscount;
                decimal baseTotal = chaletAfter + dinnerTotal + mealSelectionTotal;
                var chaletDepositAmount = existingBooking.BookingMode == BookingMode.EveningSlot
                    ? (chalet.EveningSlotSecurityDeposit ?? chalet.SecurityDepositAmount)
                    : chalet.SecurityDepositAmount;
                decimal securityDepositToAdd = model.IncludeSecurityDeposit ? chaletDepositAmount : 0m;

                decimal newTotal;
                if (model.OverridePricing && model.OverriddenTotalPrice.HasValue)
                {
                    newTotal = model.OverriddenTotalPrice.Value + securityDepositToAdd;
                    existingBooking.WasOverridden = true;
                    existingBooking.OverriddenBasePrice = model.OverriddenTotalPrice.Value;
                    existingBooking.TotalPrice = model.OverriddenTotalPrice.Value + securityDepositToAdd;
                    _logger.LogInformation(
                        "Admin overrode booking {BookingId} price. Original: {Original}, Override: {Override}, Security: {Security}, Final: {Final}",
                        existingBooking.Id, baseTotal, model.OverriddenTotalPrice.Value, securityDepositToAdd, newTotal);
                }
                else
                {
                    newTotal = baseTotal + securityDepositToAdd;
                    existingBooking.WasOverridden = false;
                    existingBooking.OverriddenBasePrice = null;
                }

                existingBooking.Discount = model.Discount;
                existingBooking.CouponDiscount = chaletDiscount;
                existingBooking.SecurityDepositAmount = securityDepositToAdd;
                existingBooking.TotalPrice = newTotal;
                existingBooking.ChaletBasePrice = chaletPortion;
                existingBooking.MealsTotal = dinnerTotal + mealSelectionTotal;

                // Update remaining balance snapshot when total changes on a partial-payment booking
                if (existingBooking.IsPartialPayment && existingBooking.RemainingPaymentCollectedAt == null)
                    existingBooking.RemainingBalance = Math.Max(0, newTotal - existingBooking.TotalPaid);

                // Set booking status — only change status when a payment action is explicitly chosen
                if (newTotal > previousTotal)
                {
                    switch (action)
                    {
                        case "updateAndProceed":
                            existingBooking.Status = BookingStatus.PaymentProcessing;
                            existingBooking.PendingExpiresAt = DateTime.UtcNow.AddMinutes(PAYMENT_TIMEOUT_MINUTES);
                            break;
                        case "updateAndSendLink":
                            existingBooking.Status = BookingStatus.PaymentPending;
                            existingBooking.ReviewToken = Guid.NewGuid().ToString("N");
                            existingBooking.PaymentTokenExpiresAt = DateTime.UtcNow.AddMinutes(PAYMENT_TIMEOUT_MINUTES);
                            existingBooking.PendingExpiresAt = DateTime.UtcNow.AddMinutes(PAYMENT_TIMEOUT_MINUTES);
                            break;
                        // "updateBooking" falls through: preserve existing status
                    }
                }
                else if (newTotal < previousTotal && action != "updateBooking")
                {
                    ModelState.AddModelError("", "When the updated total is lower, only 'Update Booking' is permitted.");
                    PopulateViewModelCollections(model);
                    ViewBag.MealSelection = BuildMealSelectionForAdmin(existingBooking);
                    return View(model);
                }
                // Same price or "updateBooking" action: preserve existing status (no change)

                _unitOfWork.Booking.Update(existingBooking);
                _unitOfWork.Save();

                _auditLog.Log("Booking", existingBooking.Id, "Modified", "Booking details modified");

                // Reuse existing data instead of re-querying
                var vm = new BookingVM
                {
                    Booking = existingBooking,
                    Chalet = existingBooking.Chalet,
                    MealSelection = BuildMealSelectionForAdmin(existingBooking)
                };

                var contactInfo = _unitOfWork.ContactInfo.GetAll().FirstOrDefault();
                var adminPhones = await _userManager.Users
                    .Where(u => !string.IsNullOrEmpty(u.PhoneNumber))
                    .Select(u => u.PhoneNumber)
                    .ToListAsync();

                // Handle refund notification
                if (newTotal < previousTotal)
                {
                    decimal refundAmount = previousTotal - newTotal;
                    var refundPlaceholders = new Dictionary<string, string>
                    {
                        { "BookingId",     existingBooking.Id.ToString() },
                        { "GuestName",     existingBooking.GuestName },
                        { "ChaletName",    vm.Chalet?.Name ?? "" },
                        { "ChaletNameAr",  vm.Chalet?.NameAr ?? "" },
                        { "OriginalPrice", previousTotal.ToString("0.000", CultureInfo.InvariantCulture) },
                        { "NewPrice",      newTotal.ToString("0.000", CultureInfo.InvariantCulture) },
                        { "RefundAmount",  refundAmount.ToString("0.000", CultureInfo.InvariantCulture) },
                    };
                    var modifyConfig = await _siteConfigService.GetConfigurationAsync();
                    if (modifyConfig.IsWhatsAppEnabled)
                    {
                        var refundMessage = await _whatsAppTemplateService.RenderBilingualAsync("RefundNotification", refundPlaceholders);
                        foreach (var phone in adminPhones)
                            _messageQueue.EnqueueWhatsApp(phone, refundMessage);
                    }
                }
                // Handle additional payment
                else if (newTotal > previousTotal)
                {
                    decimal additionalAmount = newTotal - previousTotal;
                    string orderId = $"ADD{existingBooking.Id}{DateTime.UtcNow:yyyyMMddHHmmss}";
                    string reviewToken = Guid.NewGuid().ToString("N");

                    var additionalPayment = new Payment
                    {
                        BookingId = existingBooking.Id,
                        Amount = additionalAmount,
                        PaymentStatus = "Initiated",
                        UpdatedAt = DateTime.UtcNow,
                        ReviewToken = reviewToken,
                        SipgOrderId = orderId,
                    };
                    _unitOfWork.Payment.Add(additionalPayment);
                    _unitOfWork.Save();

                    string successUrl = Url.Action("AdditionalPaymentSuccess", "Booking",
                        new { area = "", paymentId = additionalPayment.Id, token = reviewToken }, Request.Scheme);
                    string cancelUrl = Url.Action("AdditionalPaymentCancel", "Booking",
                        new { area = "", paymentId = additionalPayment.Id, token = reviewToken }, Request.Scheme);

                    var response = await _sipgService.CreatePaymentRequestAsync(
                        existingBooking.Id, additionalAmount, existingBooking.GuestName,
                        successUrl, cancelUrl, orderId);

                    if (!response.Success)
                    {
                        ModelState.AddModelError("", "Failed to create payment request.");
                        PopulateViewModelCollections(model);
                        ViewBag.MealSelection = BuildMealSelectionForAdmin(existingBooking);
                        return View(model);
                    }

                    additionalPayment.SipgEncryptedRequest = response.EncryptedRequest;
                    _unitOfWork.Payment.Update(additionalPayment);
                    _unitOfWork.Save();

                    if (action == "updateAndProceed")
                    {
                        string paymentUrl = Url.Action("ProcessAdditionalPayment", "Booking",
                            new { area = "", paymentId = additionalPayment.Id, token = reviewToken }, Request.Scheme);
                        return Redirect(paymentUrl);
                    }
                    else if (action == "updateAndSendLink")
                    {
                        string paymentLink = Url.Action("ProcessAdditionalPayment", "Booking",
                            new { area = "", paymentId = additionalPayment.Id, token = reviewToken }, Request.Scheme);
                        var addlPayPlaceholders = new Dictionary<string, string>
                        {
                            { "GuestName",        existingBooking.GuestName },
                            { "ChaletName",       vm.Chalet?.Name ?? "" },
                            { "ChaletNameAr",     vm.Chalet?.NameAr ?? "" },
                            { "OriginalPrice",    previousTotal.ToString("0.000", CultureInfo.InvariantCulture) },
                            { "NewPrice",         newTotal.ToString("0.000", CultureInfo.InvariantCulture) },
                            { "AdditionalAmount", additionalAmount.ToString("0.000", CultureInfo.InvariantCulture) },
                            { "PaymentLink",      paymentLink },
                        };
                        var addlLinkConfig = await _siteConfigService.GetConfigurationAsync();
                        if (addlLinkConfig.IsWhatsAppEnabled)
                        {
                            var paymentLinkMessage = await _whatsAppTemplateService.RenderBilingualAsync("AdditionalPaymentLink", addlPayPlaceholders);
                            _messageQueue.EnqueueWhatsApp(existingBooking.GuestPhone, paymentLinkMessage);
                        }

                        skipGeneralUpdateMessage = true;
                        TempData["Success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم تحديث الحجز وإرسال رابط الدفع!" : "Booking updated and payment link sent!";
                    }
                }

                // Send notifications in parallel
                var notificationTasks = new List<Task>();
                var modNotifConfig = await _siteConfigService.GetConfigurationAsync();

                if (modNotifConfig.IsWhatsAppEnabled)
                {
                    if (!skipGeneralUpdateMessage && sendGuestNotifications)
                    {
                        var messageBody = await _whatsAppTemplateService.RenderBilingualAsync("BookingModification", BuildBookingPlaceholders(vm));
                        _messageQueue.EnqueueWhatsApp(existingBooking.GuestPhone, messageBody);
                    }

                    if (contactInfo?.ChefPhone != null)
                    {
                        bool hasMeals = (vm.MealSelection?.DailySelections?.Any(d =>
                            d.SelectedBreakfastId.HasValue || d.SelectedDinnerId.HasValue ||
                            (d.SelectedAddOns?.Any(a => a.Quantity > 0) ?? false)) ?? false) ||
                            (vm.DinnerOptions?.Any(d => d.PlateCount > 0) ?? false);

                        if (hasMeals)
                        {
                            var chefUpdateMessage = await _whatsAppTemplateService.RenderBilingualAsync("ChefUpdate", BuildBookingPlaceholders(vm));
                            _messageQueue.EnqueueWhatsApp(contactInfo.ChefPhone, chefUpdateMessage);
                        }
                    }

                    if (adminPhones.Any())
                    {
                        var adminPlaceholders = BuildBookingPlaceholders(vm);
                        adminPlaceholders["ActionTypeAr"] = "تعديل";
                        adminPlaceholders["ActionTypeEn"] = "Modified";
                        var adminMessage = await _whatsAppTemplateService.RenderBilingualAsync("AdminNotification", adminPlaceholders);
                        foreach (var phone in adminPhones)
                            _messageQueue.EnqueueWhatsApp(phone, adminMessage);
                    }
                }

                if (modNotifConfig.IsSmsEnabled && !string.IsNullOrEmpty(chalet.GateSimNumber))
                {
                    var gateCommandService = new WebUtilities.GateCommandService(_unitOfWork);
                    var gateCommand = gateCommandService.GenerateGateCommand(
                        existingBooking.GuestPhone,
                        existingBooking.CheckInDate,
                        existingBooking.CheckOutDate,
                        chalet.Id);
                    notificationTasks.Add(_smsalaSmsService.SendSmsCommandAsync(
                        chalet.GateSimNumber,
                        gateCommand));
                }
                
                await Task.WhenAll(notificationTasks);

                _logger.LogInformation("Admin modified booking. Booking ID: {BookingId}", existingBooking.Id);
                TempData["Success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم تحديث الحجز بنجاح!" : "Booking updated successfully!";
                return RedirectToAction(nameof(Details), new { bookingId = model.Booking.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in ModifyBooking POST action. BookingId: {BookingId}", model.Booking.Id);
                ModelState.AddModelError("", "An unexpected error occurred while updating the booking. Please try again later.");
                PopulateViewModelCollections(model);
                return View(model);
            }
        }

        /// <summary>
        /// POST: /Admin/BookingManagement/CancelBooking
        /// Cancels a booking
        /// May add a cancellation reason in future
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBookingAsync(int bookingId, string cancellationReason)
        {
            try
            {
                var booking = _unitOfWork.Booking.Get(b => b.Id == bookingId, includeProperties: "Chalet");
                if (booking == null)
                {
                    return Json(new { success = false, message = "Booking not found." });
                }

                var admin = User?.Identity?.Name.Split('@')[0];
                booking.Status = BookingStatus.Cancelled;
                booking.Notes = $"Cancelled by {admin}";
                booking.UpdatedAt = DateTime.Now;

                if (!string.IsNullOrEmpty(cancellationReason))
                {
                    booking.Notes += $": {cancellationReason}";
                }

                _unitOfWork.Booking.Update(booking);
                _unitOfWork.Save();

                _auditLog.Log("Booking", bookingId, "Cancelled", "Booking cancelled");

                var model = new BookingVM
                {
                    Booking = booking,
                    Chalet = booking.Chalet
                };
                model.MealSelection = BuildMealSelectionForAdmin(booking);

                var cancelConfig = await _siteConfigService.GetConfigurationAsync();
                if (cancelConfig.IsWhatsAppEnabled)
                {
                    var cancelPlaceholders = new Dictionary<string, string>
                    {
                        { "GuestName",   booking.GuestName },
                        { "ChaletName",  booking.Chalet?.Name ?? "" },
                        { "ChaletNameAr", booking.Chalet?.NameAr ?? "" },
                    };
                    var messageBody = await _whatsAppTemplateService.RenderBilingualAsync("BookingCancellation", cancelPlaceholders);
                    _messageQueue.EnqueueWhatsApp(booking.GuestPhone, messageBody);

                    var contactInfo = _unitOfWork.ContactInfo.GetAll().FirstOrDefault();
                    if (contactInfo?.ChefPhone != null && model.MealSelection?.DailySelections != null)
                    {
                        var hadMeals = model.MealSelection.DailySelections.Any(d =>
                            d.SelectedBreakfastId.HasValue || d.SelectedDinnerId.HasValue || (d.SelectedAddOns?.Any() == true));

                        if (hadMeals)
                        {
                            var chefMessage = await _whatsAppTemplateService.RenderBilingualAsync("ChefCancellation", BuildBookingPlaceholders(model));
                            _messageQueue.EnqueueWhatsApp(contactInfo.ChefPhone, chefMessage);
                        }
                    }

                    var adminCancelPlaceholders = BuildBookingPlaceholders(model);
                    adminCancelPlaceholders["ActionTypeAr"] = "إلغاء";
                    adminCancelPlaceholders["ActionTypeEn"] = "Cancelled";
                    var adminMessage = await _whatsAppTemplateService.RenderBilingualAsync("AdminNotification", adminCancelPlaceholders);
                    var admins = await _userManager.Users.Where(u => !string.IsNullOrEmpty(u.PhoneNumber)).ToListAsync();

                    foreach (var user in admins)
                    {
                        _messageQueue.EnqueueWhatsApp(user.PhoneNumber, adminMessage);
                    }
                }

                _logger.LogInformation("Admin cancelled booking. Booking ID: {BookingId}", bookingId);
                return Json(new { success = true, message = "Booking cancelled successfully!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling booking. BookingId: {BookingId}", bookingId);
                return Json(new { success = false, message = "Failed to cancel booking. Please try again." });
            }
        }

        /// <summary>
        /// POST: /Admin/BookingManagement/ConfirmBooking
        /// Confirms a pending booking and moves temporary ID image to permanent storage
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmBookingAsync(int bookingId)
        {
            try
            {
                var booking = _unitOfWork.Booking.Get(b => b.Id == bookingId);
                if (booking == null)
                {
                    return NotFound();
                }

                // Validate booking is in a confirmable state
                if (booking.Status != BookingStatus.Pending)
                {
                    TempData["Error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "الحجز ليس في حالة انتظار ولا يمكن تأكيده." : "Booking is not in a pending state and cannot be confirmed.";

                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new { success = false, message = "Booking is not pending." });
                    }
                    return RedirectToAction(nameof(Index));
                }

                // Process ID image movement from temp to permanent storage
                if (!string.IsNullOrEmpty(booking.IdImageUrl) &&
                    booking.IdImageUrl.StartsWith("/temp/bookingIdImages/", StringComparison.OrdinalIgnoreCase))
                {
                    string wwwrootPath = _webHostEnvironment.WebRootPath;
                    string sourceRelativePath = booking.IdImageUrl.TrimStart('/');
                    string sourceFullPath = Path.Combine(wwwrootPath, sourceRelativePath);

                    if (System.IO.File.Exists(sourceFullPath))
                    {
                        string fileName = Path.GetFileName(sourceRelativePath);
                        if (fileName.StartsWith("temp_"))
                        {
                            // Generate new filename and paths
                            string newFileName = fileName.Replace("temp_", "");
                            string destDirectory = Path.Combine(wwwrootPath, "images", "bookingIdImages");
                            string destFullPath = Path.Combine(destDirectory, newFileName);

                            // Ensure destination directory exists
                            Directory.CreateDirectory(destDirectory);

                            // Move the file
                            System.IO.File.Move(sourceFullPath, destFullPath);

                            // Update booking with new path
                            booking.IdImageUrl = $"/images/bookingIdImages/{newFileName}";
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Temp ID image not found for booking {BookingId} at path {Path}",
                            bookingId, sourceFullPath);
                    }
                }

                // Update booking status and timestamps
                booking.TotalPaid += booking.TotalPrice;
                booking.Status = BookingStatus.Confirmed;
                booking.UpdatedAt = DateTime.Now;
                booking.PendingExpiresAt = null;

                _unitOfWork.Booking.Update(booking);
                _unitOfWork.Save();

                _auditLog.Log("Booking", bookingId, "Confirmed", "Booking confirmed");

                // Send confirmation notification
                var bookingWithDetails = _unitOfWork.Booking.Get(
                    b => b.Id == bookingId,
                    includeProperties: "Chalet");

                var vm = new BookingVM
                {
                    Booking = bookingWithDetails,
                    Chalet = bookingWithDetails.Chalet
                };
                vm.MealSelection = BuildMealSelectionForAdmin(bookingWithDetails);

                var confirmConfig = await _siteConfigService.GetConfigurationAsync();

                // Send WhatsApp confirmation to guest
                if (confirmConfig.IsWhatsAppEnabled)
                {
                    var confirmPlaceholders = BuildBookingPlaceholders(vm);
                    var messageBody = await _whatsAppTemplateService.RenderBilingualAsync("BookingConfirmation", confirmPlaceholders);
                    _messageQueue.EnqueueWhatsApp(vm.Booking.GuestPhone, messageBody);

                    // Send meal details to chef if booking has meals
                    var contactInfo = _unitOfWork.ContactInfo.GetAll().FirstOrDefault();
                    if (contactInfo?.ChefPhone != null)
                    {
                        bool hasMeals = (vm.MealSelection?.DailySelections?.Any(d =>
                            d.SelectedBreakfastId.HasValue ||
                            d.SelectedDinnerId.HasValue ||
                            (d.SelectedAddOns?.Any(a => a.Quantity > 0) ?? false)) ?? false) ||
                            (vm.DinnerOptions?.Any(d => d.PlateCount > 0) ?? false);

                        if (hasMeals)
                        {
                            var chefMessage = await _whatsAppTemplateService.RenderBilingualAsync("ChefNotification", BuildBookingPlaceholders(vm));
                            _messageQueue.EnqueueWhatsApp(contactInfo.ChefPhone, chefMessage);
                        }
                    }

                    // Send notification to admin
                    var adminPlaceholders = BuildBookingPlaceholders(vm);
                    adminPlaceholders["ActionTypeAr"] = "إنشاء";
                    adminPlaceholders["ActionTypeEn"] = "Created";
                    var adminMessage = await _whatsAppTemplateService.RenderBilingualAsync("AdminNotification", adminPlaceholders);
                    var AdminsWithPhones = await _userManager.Users
                        .Where(u => !string.IsNullOrEmpty(u.PhoneNumber))
                        .ToListAsync();
                    if (AdminsWithPhones.Any())
                    {
                        foreach (var user in AdminsWithPhones)
                        {
                            _messageQueue.EnqueueWhatsApp(user.PhoneNumber, adminMessage);
                        }
                    }
                }

                // send SMS gate code
                if (confirmConfig.IsSmsEnabled)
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

                _logger.LogInformation("Booking confirmed by admin. Booking ID: {BookingId}", bookingId);
                TempData["Success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم تأكيد الحجز بنجاح!" : "Booking confirmed successfully!";

                // Handle AJAX response
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Booking confirmed successfully!" });
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error confirming booking {BookingId}", bookingId);

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = "Failed to confirm booking." });
                }

                TempData["Error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "فشل تأكيد الحجز." : "Failed to confirm booking.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// GET: /Admin/BookingManagement/AdminProcessPayment/{id}
        /// Admin-only action to initiate payment via SIPG for a confirmed booking
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> AdminProcessPayment(int id)
        {
            var booking = _unitOfWork.Booking.Get(b => b.Id == id && b.Status == BookingStatus.PaymentProcessing);
            if (booking == null)
            {
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على الحجز أو أنه ليس في حالة معالجة الدفع." : "Booking not found or not in payment processing status.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            // Check for an existing pending payment
            var existingPayment = _unitOfWork.Payment.Get(p =>
                p.BookingId == booking.Id &&
                p.PaymentStatus == "Initiated" &&
                !string.IsNullOrEmpty(p.SipgEncryptedRequest));

            // probably unnecessary, but just in case
            if (existingPayment != null)
            {
                _logger.LogInformation("Reusing existing SIPG payment for Booking ID: {BookingId}, Order ID: {OrderId}",
                    booking.Id, existingPayment.SipgOrderId);

                return RedirectToAction("ProcessAdditionalPayment", "BookingManagement", new
                {
                    area = "",
                    paymentId = existingPayment.Id,
                    token = existingPayment.ReviewToken
                });
            }

            // Prepare order ID
            string orderId = $"ADMIN{booking.Id}{DateTime.UtcNow:yyyyMMddHHmmss}";

            // Create URLs pointing to the correct Admin endpoints (no placeholders needed)
            string successUrl = Url.Action("AdminPaymentSuccess", "BookingManagement", new
            {
                area = "Admin"
            }, Request.Scheme);

            string cancelUrl = Url.Action("AdminPaymentCancel", "BookingManagement", new
            {
                area = "Admin"
            }, Request.Scheme);

            // Create the payment record
            var payment = new Payment
            {
                BookingId = booking.Id,
                Amount = booking.TotalPrice,
                PaymentStatus = "Initiated",
                CreatedAt = DateTime.UtcNow,
                ReviewToken = Guid.NewGuid().ToString("N"),
                SipgOrderId = orderId
            };

            _unitOfWork.Payment.Add(payment);
            _unitOfWork.Save();

            // Generate encrypted SIPG request
            var response = await _sipgService.CreatePaymentRequestAsync(
                booking.Id,
                booking.TotalPrice,
                booking.GuestName,
                successUrl,
                cancelUrl,
                orderId
            );

            if (!response.Success || string.IsNullOrEmpty(response.EncryptedRequest))
            {
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تعذر بدء عملية الدفع. يرجى التواصل مع الدعم." : "Unable to initiate payment. Please contact support.";
                _logger.LogError("Failed to create SIPG payment for admin booking ID: {BookingId}", booking.Id);
                return RedirectToAction("Details", new { bookingId = booking.Id });
            }

            // Save encrypted request
            payment.SipgEncryptedRequest = response.EncryptedRequest;
            _unitOfWork.Payment.Update(payment);
            _unitOfWork.Save();

            _logger.LogInformation("Admin SIPG payment created for Booking ID: {BookingId}, Order ID: {OrderId}",
                booking.Id, payment.SipgOrderId);

            // Return auto-submitting form (POST to SIPG)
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
        <noscript><button type='submit'>Click here if not redirected automatically</button></noscript>
    </form>

    <script>document.getElementById('sipgForm').submit();</script>
</body>
</html>";

            return Content(html, "text/html");
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> AdminPaymentSuccess()
        {
            // Use the correct parameter names that SIPG actually sends
            string order_id = Request.Form["orderNo"].FirstOrDefault();
            string encResponse = Request.Form["encResp"].FirstOrDefault();

            if (string.IsNullOrEmpty(order_id) || string.IsNullOrEmpty(encResponse))
            {
                _logger.LogWarning("AdminPaymentSuccess called with missing parameters. Order ID: {OrderId}", order_id);
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم استلام استجابة دفع غير صالحة." : "Invalid payment response received.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            var payment = _unitOfWork.Payment.Get(p => p.SipgOrderId == order_id);
            if (payment == null)
            {
                _logger.LogWarning("AdminPaymentSuccess called for unknown order ID: {OrderId}", order_id);
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على سجل الدفع لرقم الطلب المقدم." : "Payment record not found for the provided order ID.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            var (success, result, errorMessage) = _sipgService.ProcessPaymentResponse(encResponse);
            if (!success || result == null)
            {
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "فشل التحقق من استجابة الدفع." : "Failed to verify payment response.";
                return RedirectToAction("Details", new { bookingId = payment.BookingId });
            }

            // Update payment record
            payment.PaymentStatus = result.OrderStatus;
            payment.SipgTrackingId = result.TrackingId;
            payment.BankRefNo = result.BankRefNo;
            payment.StatusCode = result.StatusCode;
            payment.StatusMessage = result.StatusMessage;
            payment.FailureMessage = result.FailureMessage;
            payment.PaymentMode = result.PaymentMode;
            payment.CardName = result.CardName;
            payment.TransactionDate = DateTime.TryParse(result.TransactionDate, out var transDate) ? transDate : null;
            payment.OrderDateTime = DateTime.TryParse(result.OrderDateTime, out var orderDate) ? orderDate : null;
            payment.Currency = result.Currency ?? "OMR";
            payment.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Payment.Update(payment);

            var booking = _unitOfWork.Booking.Get(b => b.Id == payment.BookingId);
            if (booking == null)
            {
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على الحجز." : "Booking not found.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            if (_sipgService.IsPaymentSuccessful(result.OrderStatus))
            {
                booking.TotalPaid += payment.Amount;
                booking.Status = BookingStatus.Confirmed;
                _unitOfWork.Booking.Update(booking);
                _unitOfWork.Save();

                // Prepare ViewModel for notifications
                var bookingWithDetails = _unitOfWork.Booking.Get(
                    b => b.Id == booking.Id,
                    includeProperties: "Chalet"
                );

                var vm = new BookingVM
                {
                    Booking = bookingWithDetails,
                    Chalet = bookingWithDetails.Chalet
                };
                vm.MealSelection = BuildMealSelectionForAdmin(bookingWithDetails);

                var adminPayConfig = await _siteConfigService.GetConfigurationAsync();

                // Guest WhatsApp
                if (adminPayConfig.IsWhatsAppEnabled)
                {
                    var guestPlaceholders = BuildBookingPlaceholders(vm);
                    var guestMessage = await _whatsAppTemplateService.RenderBilingualAsync("BookingConfirmation", guestPlaceholders);
                    _messageQueue.EnqueueWhatsApp(vm.Booking.GuestPhone, guestMessage);

                    // Send meal details to chef if booking has meals
                    var contactInfo = _unitOfWork.ContactInfo.GetAll().FirstOrDefault();
                    if (contactInfo?.ChefPhone != null)
                    {
                        bool hasMeals = (vm.MealSelection?.DailySelections?.Any(d =>
                            d.SelectedBreakfastId.HasValue ||
                            d.SelectedDinnerId.HasValue ||
                            (d.SelectedAddOns?.Any(a => a.Quantity > 0) ?? false)) ?? false) ||
                            (vm.DinnerOptions?.Any(d => d.PlateCount > 0) ?? false);

                        if (hasMeals)
                        {
                            var chefMessage = await _whatsAppTemplateService.RenderBilingualAsync("ChefNotification", BuildBookingPlaceholders(vm));
                            _messageQueue.EnqueueWhatsApp(contactInfo.ChefPhone, chefMessage);
                        }
                    }

                    // Admins WhatsApp
                    var adminPlaceholders = BuildBookingPlaceholders(vm);
                    adminPlaceholders["ActionTypeAr"] = "إنشاء";
                    adminPlaceholders["ActionTypeEn"] = "Created";
                    var adminMessage = await _whatsAppTemplateService.RenderBilingualAsync("AdminNotification", adminPlaceholders);
                    var AdminsWithPhones = await _userManager.Users.Where(u => !string.IsNullOrEmpty(u.PhoneNumber)).ToListAsync();
                    foreach (var admin in AdminsWithPhones)
                    {
                        _messageQueue.EnqueueWhatsApp(admin.PhoneNumber, adminMessage);
                    }
                }

                // Gate SMS
                if (adminPayConfig.IsSmsEnabled)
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

                TempData["Success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تمت عملية الدفع بنجاح وتم تأكيد الحجز." : "Payment successful and booking confirmed.";
            }
            else
            {
                booking.Status = BookingStatus.Cancelled;
                payment.PaymentStatus = "Unsuccessful";
                _unitOfWork.Booking.Update(booking);
                _unitOfWork.Save();
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم تكن عملية الدفع ناجحة." : "Payment was not successful.";
            }

            return RedirectToAction("Details", new { bookingId = booking.Id });
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        [AllowAnonymous]
        public IActionResult AdminPaymentCancel()
        {
            // Use the correct parameter names that SIPG actually sends
            string order_id = Request.Form["orderNo"].FirstOrDefault();
            string encResponse = Request.Form["encResp"].FirstOrDefault();

            if (string.IsNullOrEmpty(order_id) || string.IsNullOrEmpty(encResponse))
            {
                _logger.LogWarning("AdminPaymentCancel called with missing parameters. Order ID: {OrderId}", order_id);
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم استلام استجابة إلغاء دفع غير صالحة." : "Invalid payment cancellation response received.";
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            var payment = _unitOfWork.Payment.Get(p => p.SipgOrderId == order_id);
            if (payment == null)
            {
                _logger.LogWarning("AdminPaymentCancel called for unknown order ID: {OrderId}", order_id);
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على سجل الدفع لرقم الطلب المقدم." : "Payment record not found for the provided order ID.";
            }

            var booking = _unitOfWork.Booking.Get(b => b.Id == payment.BookingId);
            if (booking == null)
            {
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على الحجز." : "Booking not found.";
                return RedirectToAction("Index", new { area = "" });
            }

            // Optional: decrypt if response is present
            if (!string.IsNullOrEmpty(encResponse))
            {
                var (success, result, errorMessage) = _sipgService.ProcessPaymentResponse(encResponse);
                if (success && result != null)
                {
                    payment.PaymentStatus = result.OrderStatus; // Likely "Aborted" or "Cancelled"
                    payment.StatusMessage = result.StatusMessage;
                    payment.FailureMessage = result.FailureMessage;
                    payment.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    payment.PaymentStatus = "Cancelled";
                    payment.UpdatedAt = DateTime.UtcNow;
                }
            }
            else
            {
                payment.PaymentStatus = "Cancelled";
                payment.UpdatedAt = DateTime.UtcNow;
            }

            // Reset booking status to allow retry or clean rollback
            booking.Status = BookingStatus.Cancelled;
            _unitOfWork.Payment.Update(payment);
            _unitOfWork.Booking.Update(booking);
            _unitOfWork.Save();

            TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم إلغاء الدفع." : "Payment was cancelled.";
            return RedirectToAction("Details", new { bookingId = booking.Id });
        }

        /// <summary>
        /// GET: /Admin/BookingManagement/GetAvailableChalets
        /// AJAX endpoint to get chalets available for a specific date range
        /// </summary>
        [HttpGet]
        public IActionResult GetAvailableChalets(DateTime checkIn, DateTime checkOut)
        {
            try
            {
                var allChalets = _unitOfWork.Chalet.GetAll(tracked: false).ToList();
                var bookedChaletIds = _unitOfWork.Booking.GetAll(b =>
                    b.Status != BookingStatus.Cancelled &&
                    (checkIn < b.CheckOutDate && checkOut > b.CheckInDate))
                    .Select(b => b.ChaletId)
                    .Distinct()
                    .ToList();

                var availableChalets = allChalets
                    .Where(c => !bookedChaletIds.Contains(c.Id))
                    .Select(c => new { id = c.Id, name = c.Name })
                    .ToList();

                return Json(new { success = true, chalets = availableChalets });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAvailableChalets. CheckIn: {CheckIn}, CheckOut: {CheckOut}",
                    checkIn, checkOut);
                return Json(new { success = false, message = "Failed to retrieve available chalets." });
            }
        }


        /// <summary>
        /// GET: /Admin/BookingManagement/GetChaletModes
        /// Returns the booking mode config for a chalet (for dynamic form updates).
        /// </summary>
        [HttpGet]
        public IActionResult GetChaletModes(int chaletId)
        {
            var chalet = _unitOfWork.Chalet.Get(c => c.Id == chaletId, tracked: false);
            if (chalet == null)
                return Json(new { success = false });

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
        /// GET: /Admin/BookingManagement/GetBookingsJson
        /// Returns paginated and filtered bookings as JSON for DataTables
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetBookingsJson(
            string statusFilter = null,
            string paymentStatusFilter = null,
            string paymentMethodFilter = null,
            string bookingModeFilter = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            string createdByFilter = null,
            string paymentAmountFilter = null,
            string searchValue = null,
            int draw = 1,
            int start = 0,
            int length = 10,
            string sortColumn = "CreatedAt",
            string sortDirection = "desc")
        {
            try
            {
                // Base query and total count
                var baseQuery = _unitOfWork.Booking
                    .GetQueryable(includeProperties: "Chalet");
                int recordsTotal = await baseQuery.CountAsync();

                // Apply filters
                var query = baseQuery.AsQueryable();

                if (!string.IsNullOrEmpty(statusFilter)
                    && Enum.TryParse<BookingStatus>(statusFilter, out var status))
                {
                    query = query.Where(b => b.Status == status);
                }

                if (!string.IsNullOrEmpty(createdByFilter))
                {
                    bool isManual = createdByFilter.Equals("admin", StringComparison.OrdinalIgnoreCase);
                    query = query.Where(b => b.IsManual == isManual);
                }

                if (startDate.HasValue)
                {
                    query = query.Where(b => b.CheckInDate >= startDate.Value.Date);
                }

                if (endDate.HasValue)
                {
                    query = query.Where(b => b.CheckOutDate < endDate.Value.Date.AddDays(1));
                }

                if (!string.IsNullOrWhiteSpace(searchValue))
                {
                    var trimmed = searchValue.Trim();
                    var likeTerm = $"%{trimmed}%";
                    bool isNumeric = int.TryParse(trimmed, out int numericId);

                    query = query.Where(b =>
                        (isNumeric && b.Id == numericId) ||
                        EF.Functions.Like(b.GuestName, likeTerm) ||
                        EF.Functions.Like(b.GuestPhone, likeTerm) ||
                        EF.Functions.Like(b.Chalet.Name, likeTerm)
                    );
                }

                if (!string.IsNullOrEmpty(paymentMethodFilter)
                    && Enum.TryParse<PaymentMethod>(paymentMethodFilter, out var pmFilter))
                {
                    query = query.Where(b => b.PaymentMethod == pmFilter);
                }

                if (!string.IsNullOrEmpty(bookingModeFilter)
                    && Enum.TryParse<BookingMode>(bookingModeFilter, out var bm))
                {
                    query = query.Where(b => b.BookingMode == bm);
                }

                if (!string.IsNullOrEmpty(paymentStatusFilter))
                {
                    if (paymentStatusFilter == "paid")
                    {
                        var paidIds = _unitOfWork.Payment.GetAll(p => p.PaymentStatus == "Successful")
                            .Select(p => p.BookingId).ToHashSet();
                        query = query.Where(b => paidIds.Contains(b.Id));
                    }
                    else if (paymentStatusFilter == "unpaid")
                    {
                        var allPaymentIds = _unitOfWork.Payment.GetAll()
                            .Select(p => p.BookingId).ToHashSet();
                        query = query.Where(b => !allPaymentIds.Contains(b.Id));
                    }
                    else if (paymentStatusFilter == "initiated")
                    {
                        var initiatedIds = _unitOfWork.Payment.GetAll(p => p.PaymentStatus == "Initiated")
                            .Select(p => p.BookingId).ToHashSet();
                        query = query.Where(b => initiatedIds.Contains(b.Id));
                    }
                }

                if (!string.IsNullOrEmpty(paymentAmountFilter))
                {
                    query = paymentAmountFilter switch
                    {
                        "full" => query.Where(b => !b.IsPartialPayment),
                        "partialDue" => query.Where(b => b.IsPartialPayment && b.RemainingPaymentCollectedAt == null),
                        "partialCollected" => query.Where(b => b.IsPartialPayment && b.RemainingPaymentCollectedAt != null),
                        _ => query
                    };
                }

                int recordsFiltered = await query.CountAsync();

                // Whitelist sorting
                var columnMap = new Dictionary<string, Expression<Func<Booking, object>>>(StringComparer.OrdinalIgnoreCase)
                {
                    { "Id",          b => b.Id },
                    { "GuestName",   b => b.GuestName },
                    { "GuestPhone",  b => b.GuestPhone },
                    { "CheckInDate", b => b.CheckInDate },
                    { "CheckOutDate",b => b.CheckOutDate },
                    { "Status",      b => b.Status },
                    { "TotalPrice",  b => b.TotalPrice },
                    { "CreatedAt",   b => b.CreatedAt }
                };

                if (!columnMap.TryGetValue(sortColumn, out var sortExpr))
                    sortExpr = b => b.CreatedAt;

                query = sortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase)
                    ? query.OrderBy(sortExpr)
                    : query.OrderByDescending(sortExpr);

                // Clamp paging
                start = Math.Max(0, start);
                length = Math.Clamp(length, 1, 100);

                var page = await query
                    .Skip(start)
                    .Take(length)
                    .ToListAsync();

                var bookingIds = page.Select(b => b.Id).ToList();
                var payments = _unitOfWork.Payment.GetAll(p => bookingIds.Contains(p.BookingId))
                    .GroupBy(p => p.BookingId)
                    .ToDictionary(g => g.Key, g => g.OrderByDescending(p => p.CreatedAt).First().PaymentStatus);

                bool isArabicJson = CultureInfo.CurrentCulture.Name.StartsWith("ar");
                var data = page.Select(b => new
                {
                    id = b.Id,
                    chaletName = isArabicJson && !string.IsNullOrEmpty(b.Chalet?.NameAr) ? b.Chalet.NameAr : (b.Chalet?.Name ?? ""),
                    guestName = b.GuestName,
                    guestPhone = b.GuestPhone,
                    checkInDate = b.CheckInDate.ToString("yyyy-MM-dd"),
                    checkOutDate = b.CheckOutDate.ToString("yyyy-MM-dd"),
                    checkInTime = b.CheckInDate.ToString("hh:mm tt"),
                    checkOutTime = b.CheckOutDate.ToString("hh:mm tt"),
                    nights = (b.CheckOutDate.Date - b.CheckInDate.Date).Days,
                    bookingMode = b.BookingMode.ToString(),
                    status = b.Status.ToString(),
                    paymentMethod = b.PaymentMethod.ToString(),
                    paymentStatus = b.PaymentMethod switch
                    {
                        PaymentMethod.CashOnArrival =>
                            b.TotalPaid > 0 ? "Paid" : "CashDue",
                        PaymentMethod.ManualTransfer =>
                            b.Status == BookingStatus.AwaitingPaymentVerification ? "AwaitingReview"
                            : b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed ? "Paid"
                            : b.Status == BookingStatus.PaymentFailed ? "Rejected"
                            : null,
                        _ => payments.TryGetValue(b.Id, out var ps)
                            ? (ps == "Successful" ? "Paid" : ps)
                            : null
                    },
                    totalPrice = b.TotalPrice,
                    isPartialPayment = b.IsPartialPayment,
                    remainingBalance = b.RemainingBalance,
                    remainingPaymentCollectedAt = b.RemainingPaymentCollectedAt
                }).ToList();

                return Json(new
                {
                    draw = draw,
                    recordsTotal = recordsTotal,
                    recordsFiltered = recordsFiltered,
                    data = data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetBookingsJson");
                return Json(new
                {
                    draw = draw,
                    recordsTotal = 0,
                    recordsFiltered = 0,
                    data = Array.Empty<object>(),
                    error = "An error occurred while retrieving data."
                });
            }
        }


        private IQueryable<Booking> ApplySorting(IQueryable<Booking> query, string sortColumn, string sortDirection)
        {
            bool isAscending = string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase);

            // Handle special cases first
            if (string.Equals(sortColumn, "chaletName", StringComparison.OrdinalIgnoreCase))
            {
                // Sort by the Chalet's Name property
                return isAscending
                    ? query.OrderBy(b => b.Chalet.Name)
                    : query.OrderByDescending(b => b.Chalet.Name);
            }

            if (string.Equals(sortColumn, "nights", StringComparison.OrdinalIgnoreCase))
            {
                // For nights (calculated field), sort by the difference between checkout and checkin dates
                return isAscending
                    ? query.OrderBy(b => EF.Functions.DateDiffDay(b.CheckInDate, b.CheckOutDate))
                    : query.OrderByDescending(b => EF.Functions.DateDiffDay(b.CheckInDate, b.CheckOutDate));
            }

            // Map remaining DataTable column names to entity properties
            switch (sortColumn.ToLower())
            {
                case "id":
                    return isAscending ? query.OrderBy(b => b.Id) : query.OrderByDescending(b => b.Id);
                case "guestname":
                    return isAscending ? query.OrderBy(b => b.GuestName) : query.OrderByDescending(b => b.GuestName);
                case "guestphone":
                    return isAscending ? query.OrderBy(b => b.GuestPhone) : query.OrderByDescending(b => b.GuestPhone);
                case "checkindate":
                    return isAscending ? query.OrderBy(b => b.CheckInDate) : query.OrderByDescending(b => b.CheckInDate);
                case "checkoutdate":
                    return isAscending ? query.OrderBy(b => b.CheckOutDate) : query.OrderByDescending(b => b.CheckOutDate);
                case "status":
                    return isAscending ? query.OrderBy(b => b.Status) : query.OrderByDescending(b => b.Status);
                case "totalprice":
                    return isAscending ? query.OrderBy(b => b.TotalPrice) : query.OrderByDescending(b => b.TotalPrice);
                default:
                    // Default sort by CreatedAt
                    return isAscending ? query.OrderBy(b => b.CreatedAt) : query.OrderByDescending(b => b.CreatedAt);
            }
        }

        /// <summary>
        /// GET: /Admin/BookingManagement/GetBookingStats
        /// Returns booking statistics based on applied filters
        /// </summary>
        [HttpGet]
        public IActionResult GetBookingStats(
            string statusFilter = null,
            string paymentStatusFilter = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            string createdByFilter = null)
        {
            try
            {
                // Create the base query
                IQueryable<Booking> query = _unitOfWork.Booking
                    .GetQueryable(includeProperties: "Chalet");

                // Apply the same filters as in GetBookingsJson
                if (!string.IsNullOrEmpty(statusFilter) && Enum.TryParse<BookingStatus>(statusFilter, out var status))
                {
                    query = query.Where(b => b.Status == status);
                }

                if (!string.IsNullOrEmpty(createdByFilter))
                {
                    bool isManual = createdByFilter.ToLower() == "admin";
                    query = query.Where(b => b.IsManual == isManual);
                }

                if (startDate.HasValue)
                {
                    query = query.Where(b => b.CheckInDate >= startDate.Value.Date);
                }

                if (endDate.HasValue)
                {
                    query = query.Where(b => b.CheckOutDate <= endDate.Value.Date.AddDays(1));
                }

                if (!string.IsNullOrEmpty(paymentStatusFilter))
                {
                    if (paymentStatusFilter == "paid")
                    {
                        var paidIds = _unitOfWork.Payment.GetAll(p => p.PaymentStatus == "Successful")
                            .Select(p => p.BookingId).ToHashSet();
                        query = query.Where(b => paidIds.Contains(b.Id));
                    }
                    else if (paymentStatusFilter == "unpaid")
                    {
                        var allPaymentIds = _unitOfWork.Payment.GetAll()
                            .Select(p => p.BookingId).ToHashSet();
                        query = query.Where(b => !allPaymentIds.Contains(b.Id));
                    }
                    else if (paymentStatusFilter == "initiated")
                    {
                        var initiatedIds = _unitOfWork.Payment.GetAll(p => p.PaymentStatus == "Initiated")
                            .Select(p => p.BookingId).ToHashSet();
                        query = query.Where(b => initiatedIds.Contains(b.Id));
                    }
                }

                // Calculate total bookings
                int totalBookings = query.Count();

                // Calculate total revenue
                decimal totalRevenue = query.Where(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed)
                    .Sum(b => b.TotalPrice - b.SecurityDepositAmount);

                // Get first day of current month
                var firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

                // Calculate bookings this month
                int bookingsThisMonth = query.Count(b => b.CheckInDate >= firstDayOfMonth);

                // Calculate revenue this month
                decimal revenueThisMonth = query
                    .Where(b => b.CheckInDate >= firstDayOfMonth &&
                                (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed))
                    .Sum(b => b.TotalPrice - b.SecurityDepositAmount);

                return Json(new
                {
                    totalBookings,
                    totalRevenue,
                    bookingsThisMonth,
                    revenueThisMonth,
                    currentMonth = DateTime.Now.ToString("MMMM")
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetBookingStats");
                return Json(new
                {
                    error = "An error occurred while retrieving statistics."
                });
            }
        }

        #region Helper Methods
        private void PopulateViewModelCollections(BookingVM model)
        {
            var isArabic = CultureInfo.CurrentCulture.Name.StartsWith("ar");
            var chalets = _unitOfWork.Chalet.GetAll();
            model.ChaletList = chalets.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = isArabic ? c.NameAr : c.Name
            }).ToList();

            if (model.Booking != null && model.Booking.ChaletId > 0 && model.Chalet == null)
            {
                model.Chalet = _unitOfWork.Chalet.Get(c => c.Id == model.Booking.ChaletId);
            }
        }

        /// <summary>
        /// Returns the actual physical occupancy range for a booking, including the cleaning buffer.
        /// EveningSlot: times stored directly in CheckInDate/CheckOutDate.
        /// FullDay: reconstructed from the chalet's CheckInTime/CheckOutTime.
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
        /// </summary>
        private static bool HasTimeConflict(Booking proposed, IEnumerable<Booking> candidates, Chalet chalet)
        {
            var proposedEnd = proposed.BookingMode == BookingMode.EveningSlot
                ? proposed.CheckOutDate
                : proposed.CheckOutDate.Date + chalet.CheckOutTime.ToTimeSpan();
            var proposedStart = proposed.BookingMode == BookingMode.EveningSlot
                ? proposed.CheckInDate
                : proposed.CheckInDate.Date + chalet.CheckInTime.ToTimeSpan();

            return candidates.Any(b =>
            {
                var (s, e) = GetOccupancyRange(b, chalet);
                return proposedStart < e && proposedEnd > s;
            });
        }

        private decimal CalculateTotalPrice(Booking booking, Chalet chalet, List<DinnerOption> dinnerOptions, MealSelectionViewModel mealSelection = null)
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
                // Determine if it's a weekend
                bool isWeekend = currentDate.DayOfWeek == DayOfWeek.Thursday || currentDate.DayOfWeek == DayOfWeek.Friday;
                decimal basePrice = isWeekend ? chalet.WeekendPrice : chalet.WeekdayPrice;
                // Apply price adjustments
                decimal adjustmentAmount = 0;
                foreach (var adjustment in chalet.PriceAdjustments)
                {
                    if (currentDate >= adjustment.StartDate?.Date && currentDate <= adjustment.EndDate?.Date)
                    {
                        adjustmentAmount += adjustment.AdjustmentAmount;
                    }
                }
                // Add to total chalet price
                chaletPrice += basePrice + adjustmentAmount;
                currentDate = currentDate.AddDays(1);
            }
            }

            // Calculate dinner total price
            decimal dinnerPrice = 0;
            foreach (var dinner in dinnerOptions)
            {
                dinnerPrice += dinner.Price * dinner.PlateCount;
            }

            // NEW: Calculate meal selection price
            decimal mealSelectionPrice = 0;
            if (mealSelection != null && mealSelection.UseNewMealSystem)
            {
                foreach (var dailySelection in mealSelection.DailySelections)
                {
                    // Add breakfast cost
                    if (dailySelection.SelectedBreakfastId.HasValue)
                    {
                        var breakfast = _unitOfWork.MealType.Get(m => m.Id == dailySelection.SelectedBreakfastId.Value);
                        if (breakfast != null)
                        {
                            mealSelectionPrice += breakfast.Price;
                        }
                    }

                    // Add dinner cost
                    if (dailySelection.SelectedDinnerId.HasValue)
                    {
                        var dinner = _unitOfWork.MealType.Get(m => m.Id == dailySelection.SelectedDinnerId.Value);
                        if (dinner != null)
                        {
                            mealSelectionPrice += dinner.Price;
                        }
                    }

                    // Add add-on costs
                    if (dailySelection.SelectedAddOns != null)
                    {
                        foreach (var addon in dailySelection.SelectedAddOns)
                        {
                            var dbAddOn = _unitOfWork.AddOn.Get(a => a.Id == addon.AddOnId);
                            if (dbAddOn != null)
                            {
                                mealSelectionPrice += dbAddOn.Price * addon.Quantity;
                            }
                        }
                    }
                }
            }

            return chaletPrice + dinnerPrice + mealSelectionPrice;
        }

        private DateTime ConvertToOmanTime(DateTime utcDateTime)
        {
            TimeZoneInfo omanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Muscat");
            return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, omanTimeZone);
        }

        // START: helpers for Meals Selection - Duplicate in BookingController
        private MealSelectionViewModel BuildMealSelectionForAdmin(Booking booking)
        {
            var existingMealSelections = _unitOfWork.BookingMealSelection.GetAll(
                bms => bms.BookingId == booking.Id,
                includeProperties: "BreakfastType,DinnerType",
                tracked: false).ToList();

            var existingAddOnSelections = _unitOfWork.BookingAddOnSelection.GetAll(
                bas => bas.BookingId == booking.Id,
                includeProperties: "AddOn",
                tracked: false).ToList();

            if (!existingMealSelections.Any() && !existingAddOnSelections.Any())
                return null;

            var allMealTypes = _unitOfWork.MealType.GetAll(tracked: false).ToList();
            var allBreakfasts = allMealTypes.Where(m => m.MealCategory == "breakfast").ToList();
            var allDinners = allMealTypes.Where(m => m.MealCategory == "dinner").ToList();

            var mealSelection = new MealSelectionViewModel
            {
                UseNewMealSystem = true,
                DailySelections = new List<DailyMealSelectionViewModel>(),
                AvailableBreakfasts = allBreakfasts.Select(MapMealTypeForAdmin).ToList(),
                AvailableDinners = allDinners.Select(MapMealTypeForAdmin).ToList()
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
                    BreakfastTypeName = dailyMeal?.BreakfastType?.Name,
                    BreakfastTypeNameAr = dailyMeal?.BreakfastType?.NameAr,
                    DinnerTypeName = dailyMeal?.DinnerType?.Name,
                    DinnerTypeNameAr = dailyMeal?.DinnerType?.NameAr,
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

                mealSelection.DailySelections.Add(dailySelection);
            }

            return mealSelection;
        }
        private MealSelectionViewModel BuildMealSelectionForAdminModify(Booking booking)
        {
            var existingMealSelections = _unitOfWork.BookingMealSelection.GetAll(
                bms => bms.BookingId == booking.Id,
                includeProperties: "BreakfastType,DinnerType",
                tracked: false).ToList();

            var existingAddOnSelections = _unitOfWork.BookingAddOnSelection.GetAll(
                bas => bas.BookingId == booking.Id,
                includeProperties: "AddOn",
                tracked: false).ToList();

            if (!existingMealSelections.Any() && !existingAddOnSelections.Any())
                return null;

            var allMealTypes = _unitOfWork.MealType.GetAll(u => u.IsActive, tracked: false).ToList();
            var allBreakfasts = allMealTypes.Where(m => m.MealCategory == "breakfast").ToList();
            var allDinners = allMealTypes.Where(m => m.MealCategory == "dinner").ToList();

            var allAddOns = _unitOfWork.AddOn.GetAll(u => u.IsActive, tracked: false).ToList();

            var mealSelection = new MealSelectionViewModel
            {
                UseNewMealSystem = true,
                DailySelections = new List<DailyMealSelectionViewModel>(),
                AvailableBreakfasts = allBreakfasts.Select(MapMealTypeForAdmin).ToList(),
                AvailableDinners = allDinners.Select(MapMealTypeForAdmin).ToList(),
                AvailableAddOns = allAddOns.Select(MapAddOnForAdmin).ToList()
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

                mealSelection.DailySelections.Add(dailySelection);
            }

            return mealSelection;
        }
        private MealTypeViewModel MapMealTypeForAdmin(MealType m) => new MealTypeViewModel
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
            Source = m.Source,
            ServingSize = m.ServingSize
        };
        private MealSelectionViewModel BuildEmptyMealSelectionForAdmin()
        {
            var allMealTypes = _unitOfWork.MealType.GetAll(u=>u.IsActive, tracked: false).ToList();
            var allBreakfasts = allMealTypes.Where(m => m.MealCategory == "breakfast").ToList();
            var allDinners = allMealTypes.Where(m => m.MealCategory == "dinner").ToList();

            // Get all available add-ons
            var allAddOns = _unitOfWork.AddOn.GetAll(u=>u.IsActive, tracked: false).ToList();

            return new MealSelectionViewModel
            {
                UseNewMealSystem = true,
                DailySelections = new List<DailyMealSelectionViewModel>(), // Empty for new bookings
                AvailableBreakfasts = allBreakfasts.Select(MapMealTypeForAdmin).ToList(),
                AvailableDinners = allDinners.Select(MapMealTypeForAdmin).ToList(),
                AvailableAddOns = allAddOns.Select(MapAddOnForAdmin).ToList()
            };
        }
        private AddOnViewModel MapAddOnForAdmin(AddOn addon) => new AddOnViewModel
        {
            Id = addon.Id,
            Name = addon.Name,
            NameAr = addon.NameAr,
            Price = addon.Price,
            ImageUrl = addon.ImageUrl,
            Source = addon.Source
        };
        // END

        #region WhatsApp Placeholder Helpers
        private static Dictionary<string, string> BuildBookingPlaceholders(BookingVM vm)
        {
            bool showPrice = !(vm.Booking?.IsFromBookingCom ?? false);
            string price = vm.Booking?.TotalPrice.ToString("0.000", CultureInfo.InvariantCulture) ?? "";

            string priceLineAr = showPrice ? $"💵 **السعر الإجمالي**: {price} ريال عماني\n" : "";
            string priceLineEn = showPrice ? $"💵 **Total Price**: {price} OMR\n" : "";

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
                { "GuestName",       vm.Booking?.GuestName ?? "" },
                { "GuestPhone",      vm.Booking?.GuestPhone ?? "" },
                { "ChaletName",      vm.Chalet?.Name ?? "" },
                { "ChaletNameAr",    vm.Chalet?.NameAr ?? "" },
                { "CheckInDate",     checkInDateEn },
                { "CheckInDateAr",   checkInDateAr },
                { "CheckOutDate",    checkOutDateEn },
                { "CheckOutDateAr",  checkOutDateAr },
                { "CheckInTime",     checkInTimeEn },
                { "CheckOutTime",    checkOutTimeEn },
                { "CheckInTimeAr",   checkInTimeAr },
                { "CheckOutTimeAr",  checkOutTimeAr },
                { "NumberOfGuests",  vm.Booking?.NumberOfGuests.ToString() ?? "" },
                { "TotalPrice",      price },
                { "PriceLineAr",     priceLineAr },
                { "PriceLineEn",     priceLineEn },
                { "MealDetailsAr",   BuildMealDetailsAr(vm.MealSelection) },
                { "MealDetailsEn",   BuildMealDetailsEn(vm.MealSelection) },
                { "GateSimNumber",   vm.Chalet?.GateSimNumber ?? "" },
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

        #endregion

        #region Report Export

        [HttpGet]
        public IActionResult ExportExcel(string statusFilter = null, DateTime? startDate = null, DateTime? endDate = null, string createdByFilter = null)
        {
            var data = BuildBookingReportData(statusFilter, startDate, endDate, createdByFilter);
            var bytes = _reportService.GenerateBookingsExcel(data);
            var fileName = $"Bookings_{statusFilter ?? "All"}_{data.Metadata.PeriodStart}_{data.Metadata.PeriodEnd}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet]
        public IActionResult ExportPdf(string statusFilter = null, DateTime? startDate = null, DateTime? endDate = null, string createdByFilter = null)
        {
            var data = BuildBookingReportData(statusFilter, startDate, endDate, createdByFilter);
            var bytes = _reportService.GenerateBookingsPdf(data);
            var fileName = $"Bookings_{statusFilter ?? "All"}_{data.Metadata.PeriodStart}_{data.Metadata.PeriodEnd}.pdf";
            return File(bytes, "application/pdf", fileName);
        }

        private BookingReportData BuildBookingReportData(string statusFilter, DateTime? startDate, DateTime? endDate, string createdByFilter)
        {
            bool isArabic = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
            var query = _unitOfWork.Booking.GetQueryable(includeProperties: "Chalet").AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter) && Enum.TryParse<BookingStatus>(statusFilter, out var status))
                query = query.Where(b => b.Status == status);

            if (!string.IsNullOrEmpty(createdByFilter))
            {
                bool isManual = createdByFilter.Equals("admin", StringComparison.OrdinalIgnoreCase);
                query = query.Where(b => b.IsManual == isManual);
            }

            if (startDate.HasValue) query = query.Where(b => b.CheckInDate >= startDate.Value.Date);
            if (endDate.HasValue) query = query.Where(b => b.CheckOutDate < endDate.Value.Date.AddDays(1));

            var bookings = query.OrderByDescending(b => b.CreatedAt).ToList();

            var filterParts = new List<string>();
            if (!string.IsNullOrEmpty(statusFilter)) filterParts.Add($"Status: {statusFilter}");
            if (!string.IsNullOrEmpty(createdByFilter)) filterParts.Add($"Created By: {createdByFilter}");

            return new BookingReportData
            {
                Metadata = new ReportMetadata
                {
                    Title = isArabic ? "تقرير الحجوزات" : "Bookings Report",
                    PeriodStart = (startDate ?? bookings.LastOrDefault()?.CheckInDate ?? DateTime.Now).ToString("yyyy-MM-dd"),
                    PeriodEnd = (endDate ?? DateTime.Now).ToString("yyyy-MM-dd"),
                    FilterDescription = filterParts.Any() ? string.Join(", ", filterParts) : "",
                    GeneratedAt = DateTime.Now.ToString("dd MMM yyyy HH:mm"),
                    IsRtl = isArabic
                },
                TotalCount = bookings.Count,
                TotalRevenue = bookings.Sum(b => b.TotalPrice - b.SecurityDepositAmount),
                Bookings = bookings.Select(b => new BookingReportRow
                {
                    Id = b.Id,
                    ChaletName = isArabic ? (b.Chalet?.NameAr ?? "") : (b.Chalet?.Name ?? ""),
                    GuestName = b.GuestName,
                    GuestPhone = b.GuestPhone ?? "",
                    CheckInDate = b.CheckInDate.ToString("dd MMM yyyy"),
                    CheckOutDate = b.CheckOutDate.ToString("dd MMM yyyy"),
                    Nights = (b.CheckOutDate - b.CheckInDate).Days,
                    Status = b.Status.ToString(),
                    TotalPrice = b.TotalPrice,
                    SecurityDeposit = b.SecurityDepositAmount,
                    Source = b.BookingSource?.ToString() ?? (b.IsManual == true ? "Manual" : "Online"),
                    PaymentDate = b.PaymentDate != default ? b.PaymentDate.ToString("dd MMM yyyy") : "",
                    BankName = b.BankName ?? ""
                }).ToList()
            };
        }

        #endregion

        #region Payment Method Actions

        /// <summary>Admin marks a cash-on-arrival booking as paid when guest arrives and pays.</summary>
        [HttpPost]
        [Authorize(Roles = SD.Role_Administrator + "," + SD.Role_BookingCoordinator)]
        public IActionResult MarkCashPaymentReceived(int bookingId)
        {
            var booking = _unitOfWork.Booking.Get(b => b.Id == bookingId);
            if (booking == null) return Json(new { success = false, message = "Booking not found." });
            if (booking.PaymentMethod != PaymentMethod.CashOnArrival)
                return Json(new { success = false, message = "This booking is not a cash-on-arrival booking." });

            booking.TotalPaid = booking.TotalPrice;
            booking.PaymentDate = DateTime.UtcNow;
            booking.UpdatedAt = DateTime.UtcNow;
            if (booking.IsPartialPayment)
            {
                booking.RemainingBalance = 0;
                booking.RemainingPaymentCollectedAt = DateTime.UtcNow;
                booking.RemainingPaymentCollectedBy = User.Identity?.Name;
            }
            _unitOfWork.Booking.Update(booking);
            _unitOfWork.Save();

            _auditLog.Log("Booking", bookingId, "PaymentReceived", "Cash payment marked as received");

            bool isArabic = CultureInfo.CurrentCulture.Name.StartsWith("ar");
            return Json(new { success = true, message = isArabic ? "تم تسجيل الدفع بنجاح." : "Cash payment recorded successfully." });
        }

        /// <summary>Admin marks the remaining balance of a partial-payment booking as collected.</summary>
        [HttpPost]
        [Authorize(Roles = SD.Role_Administrator + "," + SD.Role_BookingCoordinator)]
        public IActionResult MarkRemainingPaymentReceived(int bookingId)
        {
            var booking = _unitOfWork.Booking.Get(b => b.Id == bookingId);
            if (booking == null) return Json(new { success = false, message = "Booking not found." });
            if (!booking.IsPartialPayment || booking.RemainingBalance <= 0)
                return Json(new { success = false, message = "No remaining balance to collect." });

            booking.TotalPaid = booking.TotalPrice;
            booking.RemainingBalance = 0;
            booking.RemainingPaymentCollectedAt = DateTime.UtcNow;
            booking.RemainingPaymentCollectedBy = User.Identity?.Name;
            booking.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Booking.Update(booking);
            _unitOfWork.Save();

            _auditLog.Log("Booking", bookingId, "RemainingPaymentReceived", "Remaining balance collected");

            bool isArabic = CultureInfo.CurrentCulture.Name.StartsWith("ar");
            return Json(new { success = true, message = isArabic ? "تم تسجيل المبلغ المتبقي بنجاح." : "Remaining payment recorded successfully." });
        }

        /// <summary>Admin approves or rejects a manual transfer receipt.</summary>
        [HttpPost]
        [Authorize(Roles = SD.Role_Administrator + "," + SD.Role_BookingCoordinator)]
        public async Task<IActionResult> VerifyPaymentReceipt(int bookingId, bool approved, string? rejectionReason)
        {
            bool isArabic = CultureInfo.CurrentCulture.Name.StartsWith("ar");
            var bookingWithDetails = _unitOfWork.Booking.Get(
                b => b.Id == bookingId,
                includeProperties: "Chalet");
            if (bookingWithDetails == null)
            {
                TempData["error"] = isArabic ? "الحجز غير موجود." : "Booking not found.";
                return RedirectToAction("Index");
            }

            var siteConfig = await _siteConfigService.GetConfigurationAsync();
            var vm = new BookingVM { Booking = bookingWithDetails, Chalet = bookingWithDetails.Chalet };
            vm.MealSelection = BuildMealSelectionForAdmin(bookingWithDetails);

            if (approved)
            {
                bookingWithDetails.Status = BookingStatus.Confirmed;
                // For partial payment, only mark initial amount as paid; remaining collected on arrival
                bookingWithDetails.TotalPaid = bookingWithDetails.IsPartialPayment
                    ? bookingWithDetails.InitialPaymentAmount
                    : bookingWithDetails.TotalPrice;
                bookingWithDetails.PaymentDate = DateTime.UtcNow;
                bookingWithDetails.PaymentVerifiedAt = DateTime.UtcNow;
                bookingWithDetails.PaymentVerifiedBy = User.Identity?.Name;
                bookingWithDetails.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.Booking.Update(bookingWithDetails);
                _unitOfWork.Save();

                _auditLog.Log("Booking", bookingId, "PaymentVerified", "Payment receipt approved");

                if (siteConfig.IsWhatsAppEnabled)
                {
                    var guestMsg = await _whatsAppTemplateService.RenderBilingualAsync("ReceiptApproved", BuildBookingPlaceholders(vm));
                    _messageQueue.EnqueueWhatsApp(bookingWithDetails.GuestPhone, guestMsg);

                    var adminPlaceholders = BuildBookingPlaceholders(vm);
                    adminPlaceholders["ActionTypeAr"] = "تأكيد (تحويل يدوي)";
                    adminPlaceholders["ActionTypeEn"] = "Confirmed (Manual Transfer)";
                    var adminMsg = await _whatsAppTemplateService.RenderBilingualAsync("AdminNotification", adminPlaceholders);
                    var admins = await _userManager.Users.Where(u => !string.IsNullOrEmpty(u.PhoneNumber)).ToListAsync();
                    foreach (var admin in admins) _messageQueue.EnqueueWhatsApp(admin.PhoneNumber, adminMsg);
                }
                if (siteConfig.IsSmsEnabled && vm.Chalet?.GateSimNumber != null)
                {
                    var gateCommandService = new WebUtilities.GateCommandService(_unitOfWork);
                    var gateCommand = gateCommandService.GenerateGateCommand(bookingWithDetails.GuestPhone, bookingWithDetails.CheckInDate, bookingWithDetails.CheckOutDate, vm.Chalet.Id);
                    await _smsalaSmsService.SendSmsCommandAsync(vm.Chalet.GateSimNumber, gateCommand);
                }

                return Json(new { success = true, message = isArabic ? "تم قبول الإيصال وتأكيد الحجز." : "Receipt approved and booking confirmed." });
            }
            else
            {
                bookingWithDetails.Status = BookingStatus.PaymentFailed;
                bookingWithDetails.PaymentRejectionReason = rejectionReason;
                bookingWithDetails.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.Booking.Update(bookingWithDetails);
                _unitOfWork.Save();

                _auditLog.Log("Booking", bookingId, "PaymentRejected", "Payment receipt rejected");

                if (siteConfig.IsWhatsAppEnabled)
                {
                    var placeholders = BuildBookingPlaceholders(vm);
                    placeholders["RejectionReason"] = rejectionReason ?? "";
                    var guestMsg = await _whatsAppTemplateService.RenderBilingualAsync("ReceiptRejected", placeholders);
                    _messageQueue.EnqueueWhatsApp(bookingWithDetails.GuestPhone, guestMsg);
                }

                return Json(new { success = true, message = isArabic ? "تم رفض الإيصال." : "Receipt rejected." });
            }
        }

        #endregion

        /// <summary>Calculates the initial payment amount based on SiteConfiguration (percentage or fixed).</summary>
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