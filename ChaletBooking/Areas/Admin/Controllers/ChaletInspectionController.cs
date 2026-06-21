using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Infrastructure.Repository;
using ChaletBooking.Models;
using ChaletBooking.Web.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.PixelFormats;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using ChaletBooking.Web.Services.Interface;
using ChaletBooking.Web.Utilities;
using Microsoft.EntityFrameworkCore;


namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator + "," + SD.Role_GeneralWorker)]
    public class ChaletInspectionController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<ChaletInspectionController> _localizer;
        private readonly ILogger<ChaletInspectionController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly TimeZoneInfo omanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Muscat");
        private readonly UserManager<IdentityUser> _userManager;
        private readonly WebUtilities _webUtilities;
        private readonly IWhatsAppTemplateService _whatsAppTemplateService;
        private readonly IMessageQueueService _messageQueue;
        private readonly ISiteConfigurationService _siteConfigService;
        private readonly IAuditLogService _auditLog;

        private DateTime currentOmanTime => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, omanTimeZone);


        public ChaletInspectionController(
            IUnitOfWork unitOfWork,
            IStringLocalizer<ChaletInspectionController> localizer,
            ILogger<ChaletInspectionController> logger,
            IWebHostEnvironment webHostEnvironment,
            UserManager<IdentityUser> userManager,
            WebUtilities webUtilities,
            IWhatsAppTemplateService whatsAppTemplateService,
            IMessageQueueService messageQueue,
            ISiteConfigurationService siteConfigService,
            IAuditLogService auditLog)
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
            _userManager = userManager;
            _webUtilities = webUtilities;
            _whatsAppTemplateService = whatsAppTemplateService;
            _messageQueue = messageQueue;
            _siteConfigService = siteConfigService;
            _auditLog = auditLog;
        }

        /// <summary>
        /// Displays the chalet inspection page with recently completed bookings
        /// </summary>
        public IActionResult Index()
        {
            try
            {
                var model = new ChaletInspectionVM();
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in ChaletInspection Index action");
                return View("Error", new ErrorViewModel { });
            }
        }

        /// <summary>
        /// Updates the inspection status for a booking and handles image uploads
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateInspectionStatus(int bookingId, InspectionStatus status, string notes, List<IFormFile> images)
        {
            try
            {
                var booking = _unitOfWork.Booking.Get(b => b.Id == bookingId);
                if (booking == null)
                {
                    _logger.LogWarning("Attempted to update inspection status for non-existent booking ID: {BookingId}", bookingId);
                    return NotFound();
                }

                booking.InspectionStatus = status;
                booking.InspectionNotes = notes;
                booking.InspectedAt = DateTime.UtcNow;
                booking.InspectedBy = User.Identity?.Name?.Split('@')[0];

                string wwwrootPath = _webHostEnvironment.WebRootPath;
                string imagePath = Path.Combine(wwwrootPath, "images", "inspectionImages");

                if (!Directory.Exists(imagePath))
                    Directory.CreateDirectory(imagePath);

                if (images != null && images.Any())
                {
                    // Delete old images
                    if (booking.InspectionImageUrls != null)
                    {
                        foreach (var oldImageUrl in booking.InspectionImageUrls)
                        {
                            var fullOldPath = Path.Combine(wwwrootPath, oldImageUrl.TrimStart('/'));
                            if (System.IO.File.Exists(fullOldPath))
                                System.IO.File.Delete(fullOldPath);
                        }
                    }

                    booking.InspectionImageUrls = new List<string>();

                    foreach (var image in images)
                    {
                        string fileExtension = Path.GetExtension(image.FileName).ToLower();
                        string fileName = Guid.NewGuid().ToString() + fileExtension;
                        string fullPath = Path.Combine(imagePath, fileName);

                        using var imageStream = image.OpenReadStream();
                        using var imageResult = Image.Load<Rgba32>(imageStream); // Load with pixel format

                        // Resize to max 1200px while keeping aspect ratio
                        imageResult.Mutate(x => x.Resize(new ResizeOptions
                        {
                            Mode = ResizeMode.Max,
                            Size = new Size(1200, 1200)
                        }));

                        // Save with JPEG compression (quality 75%)
                        var encoder = new JpegEncoder { Quality = 75 };

                        using var outputStream = new FileStream(fullPath, FileMode.Create);
                        imageResult.Save(outputStream, encoder);

                        booking.InspectionImageUrls.Add($"/images/inspectionImages/{fileName}");
                    }
                }
                var bookingEntity = _unitOfWork.Booking
                    .Get(b => b.Id == bookingId, includeProperties: "Chalet");

                var bookingVm = new BookingVM
                {
                    Booking = bookingEntity,
                    Chalet = bookingEntity.Chalet
                };

                // send a whatsapp message to Admin if chalet is damaged // to be fixed later
                if (status == InspectionStatus.Failed)
                {
                    var admins = await _userManager.GetUsersInRoleAsync(SD.Role_Administrator);

                    var adminPhoneNumber = admins
                            .Where(u => !string.IsNullOrEmpty(u.PhoneNumber))
                            .Select(u => u.PhoneNumber)
                            .FirstOrDefault();

                    if (adminPhoneNumber != null)
                    {
                        var inspectConfig = await _siteConfigService.GetConfigurationAsync();
                        if (inspectConfig.IsWhatsAppEnabled)
                        {
                            var inspectionPlaceholders = new Dictionary<string, string>
                            {
                                { "BookingId",    bookingVm.Booking.Id.ToString() },
                                { "ChaletName",   bookingVm.Chalet?.Name ?? "" },
                                { "ChaletNameAr", bookingVm.Chalet?.NameAr ?? "" },
                                { "GuestName",    bookingVm.Booking.GuestName ?? "" },
                                { "CheckInDate",  bookingVm.Booking.CheckInDate.ToString("yyyy-MM-dd") },
                                { "CheckOutDate", bookingVm.Booking.CheckOutDate.ToString("yyyy-MM-dd") },
                            };
                            string message = await _whatsAppTemplateService.RenderBilingualAsync("ChaletInspectionFailed", inspectionPlaceholders);
                            _logger.LogError(message);
                            _messageQueue.EnqueueWhatsApp(adminPhoneNumber, message);

                            _logger.LogInformation("Sent WhatsApp alert to admin for failed inspection on booking ID: {BookingId}", bookingId);
                        }
                    }
                    else
                    {
                        _logger.LogWarning("No admin user found to send WhatsApp alert for failed inspection on booking ID: {BookingId}", bookingId);
                    }
                }

                _unitOfWork.Booking.Update(booking);
                _unitOfWork.Save();

                _auditLog.Log("Booking", bookingId, "InspectionUpdated",
                    $"Inspection status changed to {status}");

                _logger.LogInformation("Updated inspection status and compressed images for booking ID: {BookingId}", bookingId);
                TempData["Success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم تحديث حالة الفحص بنجاح!" : "Inspection status updated successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating inspection status for booking ID: {BookingId}", bookingId);
                TempData["Error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "حدث خطأ أثناء تحديث حالة الفحص." : "An error occurred while updating the inspection status.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Gets inspection history for completed inspections with pagination and search functionality
        /// </summary>
        public IActionResult History(DateTime? startDate = null, DateTime? endDate = null,
                                    string searchTerm = null, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                // Start with base query
                var query = _unitOfWork.Booking.GetAll(includeProperties: "Chalet")
                    .Where(b => b.InspectionStatus != InspectionStatus.Pending);

                // Apply date filters
                if (startDate.HasValue)
                {
                    query = query.Where(b => b.InspectedAt >= startDate.Value.Date);
                }
                if (endDate.HasValue)
                {
                    query = query.Where(b => b.InspectedAt <= endDate.Value.Date.AddDays(1));
                }

                // Apply search term filter if provided
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    query = query.Where(b =>
                        b.Chalet.Name.ToLower().Contains(searchTerm) ||
                        b.GuestName.ToLower().Contains(searchTerm) ||
                        b.GuestPhone.ToLower().Contains(searchTerm) ||
                        b.InspectedBy.ToLower().Contains(searchTerm) ||
                        (b.InspectionNotes != null && b.InspectionNotes.ToLower().Contains(searchTerm))
                    );
                }

                // Get total count for pagination
                int totalCount = query.Count();
                int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                // Ensure valid page number
                pageNumber = Math.Max(1, Math.Min(pageNumber, Math.Max(1, totalPages)));

                // Apply ordering and pagination
                var paginatedResults = query
                    .OrderByDescending(b => b.InspectedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                paginatedResults.ForEach(b =>
                {
                    if (b.InspectedAt.HasValue)
                        b.InspectedAt = ConvertToOmanTime(b.InspectedAt.Value);
                });

                // Create view model with pagination data
                var model = new ChaletInspectionHistoryVM
                {
                    InspectedBookings = paginatedResults,
                    StartDate = startDate,
                    EndDate = endDate,
                    SearchTerm = searchTerm,
                    CurrentPage = pageNumber,
                    PageSize = pageSize,
                    TotalItems = totalCount,
                    TotalPages = totalPages
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in ChaletInspection History action");
                return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
        }

        private DateTime ConvertToOmanTime(DateTime utcDateTime)
        {
            TimeZoneInfo omanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Muscat");
            return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, omanTimeZone);
        }

        #region API CALLS
        /// <summary>
        /// API endpoint to get pending inspections for DataTables
        /// </summary>
        [HttpGet]
        public IActionResult GetPendingInspections()
        {
            try
            {
                // Get bookings that are either:
                // 1. Marked as completed but not yet inspected
                // 2. Check-out date is today and time is past 1:30 PM
                // 3. Check-out date was within the last 3 days (for any missed inspections)
                var bookings = _unitOfWork.Booking.GetAll(
                    includeProperties: "Chalet")
                    .Where(b => b.Status == BookingStatus.Completed &&
                        b.InspectionStatus == InspectionStatus.Pending &&
                        (b.CheckOutDate.Date == currentOmanTime.Date && currentOmanTime.TimeOfDay > new TimeSpan(13, 30, 0) ||
                         b.CheckOutDate.Date < currentOmanTime.Date && b.CheckOutDate.Date >= currentOmanTime.Date.AddDays(-3)))
                    .OrderByDescending(b => b.CheckOutDate)
                    .ToList();

                return Json(new { data = bookings });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching pending inspections");
                return Json(new { error = "An error occurred while fetching data." });
            }
        }
        #endregion
    }
}