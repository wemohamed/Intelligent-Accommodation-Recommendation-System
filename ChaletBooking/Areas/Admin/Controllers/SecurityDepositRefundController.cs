using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Models;
using ChaletBooking.Web.ViewModels;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator + "," + SD.Role_BookingCoordinator)]
    public class SecurityDepositRefundController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SecurityDepositRefundController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly SipgService _sipgService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAuditLogService _auditLog;
        private readonly TimeZoneInfo omanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Muscat");

        public SecurityDepositRefundController(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SecurityDepositRefundController> localizer,
            ILogger<SecurityDepositRefundController> logger,
            IWebHostEnvironment webHostEnvironment,
            SipgService sipgService,
            UserManager<IdentityUser> userManager,
            IAuditLogService auditLog)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
            _sipgService = sipgService;
            _userManager = userManager;
            _auditLog = auditLog;
        }

        public IActionResult Index()
        {
            return View(new SecurityDepositRefundVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateRefundStatus(
            int depositId,
            RefundStatus status,
            IFormFile? receiptFile,
            string? notes,
            decimal? customRefundAmount = null)
        {
            try
            {
                // Get security deposit with related booking
                var deposit = _unitOfWork.BookingSecurityDeposit.Get(
                    d => d.Id == depositId,
                    includeProperties: "Booking"
                );

                if (deposit == null)
                {
                    TempData["Error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على وديعة الضمان." : "Security deposit not found.";
                    return RedirectToAction(nameof(Index));
                }

                var booking = deposit.Booking;
                if (booking == null)
                {
                    TempData["Error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على الحجز المرتبط." : "Associated booking not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Validate that deposit has an amount
                if (deposit.Amount <= 0)
                {
                    TempData["Error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "مبلغ الوديعة غير صالح." : "Invalid deposit amount.";
                    return RedirectToAction(nameof(Index));
                }

                // For Cash/ManualTransfer bookings there is no SIPG payment — skip gateway refund
                bool isNonGatewayBooking = booking != null &&
                    booking.PaymentMethod != PaymentMethod.OnlineGateway;

                // Get the successful SIPG payment (only needed for online gateway bookings)
                var payment = _unitOfWork.Payment.Get(
                    p => p.BookingId == deposit.BookingId &&
                         (p.PaymentStatus == "Success" || p.PaymentStatus == "Successful")
                );

                if (!isNonGatewayBooking && (payment == null || string.IsNullOrEmpty(payment.SipgTrackingId)))
                {
                    TempData["Error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على دفعة صالحة لمعالجة الاسترداد." : "No valid payment found for refund processing.";
                    return RedirectToAction(nameof(Index));
                }

                // Determine refund amount
                decimal refundAmount = customRefundAmount ?? deposit.Amount;

                // Validate refund amount
                if (refundAmount <= 0 || refundAmount > deposit.Amount)
                {
                    TempData["Error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? $"مبلغ الاسترداد غير صالح. يجب أن يكون بين 0 و{deposit.Amount:F3} ر.ع." : $"Invalid refund amount. Must be between 0 and {deposit.Amount:F3} OMR.";
                    return RedirectToAction(nameof(Index));
                }

                // Get current user info
                var currentUser = await _userManager.GetUserAsync(User);
                string processedBy = currentUser?.UserName ?? "System";

                // Handle receipt file upload if provided
                string? receiptUrl = deposit.ReceiptUrl; // Keep existing if no new file
                if (receiptFile != null && receiptFile.Length > 0)
                {
                    // Validate file size (5MB max)
                    if (receiptFile.Length > 5 * 1024 * 1024)
                    {
                        TempData["Error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "يجب أن يكون حجم ملف الإيصال أقل من 5 ميغابايت." : "Receipt file size must be less than 5MB.";
                        return RedirectToAction(nameof(Index));
                    }

                    // Validate file extension
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
                    var fileExtension = Path.GetExtension(receiptFile.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        TempData["Error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "يُسمح فقط بملفات JPG وPNG وPDF." : "Only JPG, PNG, and PDF files are allowed.";
                        return RedirectToAction(nameof(Index));
                    }

                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "refund-receipts");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = $"{deposit.BookingId}_{DateTime.UtcNow:yyyyMMddHHmmss}{fileExtension}";
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await receiptFile.CopyToAsync(fileStream);
                    }

                    receiptUrl = $"/uploads/refund-receipts/{uniqueFileName}";
                }

                // Process based on status
                if (status == RefundStatus.Refunded || status == RefundStatus.PartiallyRefunded)
                {
                    // For non-gateway bookings (Cash/ManualTransfer), refund is handled manually outside the system
                    if (isNonGatewayBooking)
                    {
                        deposit.Status = refundAmount >= deposit.Amount ? RefundStatus.Refunded : RefundStatus.PartiallyRefunded;
                        deposit.RefundedAmount = refundAmount;
                        deposit.RefundedAt = DateTime.UtcNow;
                        deposit.Notes = notes;
                        deposit.ReceiptUrl = receiptUrl;
                        deposit.ProcessedBy = processedBy;
                        deposit.UpdatedAt = DateTime.UtcNow;
                        if (booking != null) booking.RefundStatus = deposit.Status;
                        _unitOfWork.BookingSecurityDeposit.Update(deposit);
                        _unitOfWork.Booking.Update(booking);
                        _unitOfWork.Save();
                        _auditLog.Log("Booking", deposit.BookingId, "DepositRefunded",
                            $"Security deposit of {refundAmount:F3} OMR refunded manually");
                        TempData["success"] = $"Security deposit of {refundAmount:F3} OMR marked as refunded manually.";
                        return RedirectToAction(nameof(Index));
                    }

                    // Generate unique refund reference
                    string refundRefNo = $"REF{deposit.BookingId}_{DateTime.UtcNow:yyyyMMddHHmmss}";

                    _logger.LogInformation(
                        "Initiating SIPG refund for Booking {BookingId}, Amount: {Amount} OMR, Tracking ID: {TrackingId}",
                        deposit.BookingId, refundAmount, payment.SipgTrackingId
                    );

                    // Process refund through SIPG
                    var refundResponse = await _sipgService.ProcessRefundAsync(
                        payment.SipgTrackingId,
                        refundAmount,
                        refundRefNo
                    );

                    if (refundResponse.Success)
                    {
                        // Update security deposit record
                        deposit.Status = refundAmount >= deposit.Amount ? RefundStatus.Refunded : RefundStatus.PartiallyRefunded;
                        deposit.RefundedAmount = refundAmount;
                        deposit.RefundedAt = DateTime.UtcNow;
                        deposit.Notes = notes;
                        deposit.ReceiptUrl = receiptUrl;
                        deposit.ProcessedBy = processedBy;
                        deposit.SipgRefundReferenceNo = refundRefNo;
                        deposit.SipgRefundStatus = refundResponse.RefundStatus;
                        deposit.UpdatedAt = DateTime.UtcNow;

                        // Sync with booking if it has RefundStatus property
                        if (booking != null)
                        {
                            booking.RefundStatus = deposit.Status;
                        }

                        _unitOfWork.BookingSecurityDeposit.Update(deposit);
                        _unitOfWork.Booking.Update(booking);
                        _unitOfWork.Save();

                        _auditLog.Log("Booking", deposit.BookingId, "DepositRefunded",
                            $"Security deposit of {refundAmount:F3} OMR refunded via payment gateway");

                        _logger.LogInformation(
                            "Security deposit refund processed successfully. Booking: {BookingId}, Amount: {Amount} OMR, Reference: {RefNo}",
                            deposit.BookingId, refundAmount, refundRefNo
                        );

                        TempData["success"] = $"Security deposit of {refundAmount:F3} OMR refunded successfully via payment gateway!";
                    }
                    else
                    {
                        // Log the failed refund attempt
                        deposit.Status = RefundStatus.Failed;
                        deposit.RefundedAt = DateTime.UtcNow;
                        deposit.Notes = $"Failed: {refundResponse.Reason}. {notes}";
                        deposit.ProcessedBy = processedBy;
                        deposit.ReceiptUrl = receiptUrl;
                        deposit.SipgRefundReferenceNo = refundRefNo;
                        deposit.SipgRefundStatus = refundResponse.RefundStatus;
                        deposit.SipgRefundReason = refundResponse.Reason;
                        deposit.SipgRefundErrorCode = refundResponse.ErrorCode;
                        deposit.UpdatedAt = DateTime.UtcNow;

                        // Sync with booking
                        if (booking != null)
                        {
                            booking.RefundStatus = RefundStatus.Failed;
                        }

                        _unitOfWork.BookingSecurityDeposit.Update(deposit);
                        _unitOfWork.Booking.Update(booking);
                        _unitOfWork.Save();

                        _logger.LogError(
                            "Security deposit refund failed via SIPG. Booking: {BookingId}, Reason: {Reason}, Code: {Code}",
                            deposit.BookingId, refundResponse.Reason, refundResponse.ErrorCode
                        );

                        TempData["Error"] = $"Refund failed: {refundResponse.Reason}. Error code: {refundResponse.ErrorCode}. Please try again or contact support.";
                        return RedirectToAction(nameof(Index));
                    }
                }
                else if (status == RefundStatus.Withheld)
                {
                    // No SIPG call needed for withheld deposits
                    deposit.Status = RefundStatus.Withheld;
                    deposit.RefundedAt = DateTime.UtcNow;
                    deposit.Notes = notes;
                    deposit.ReceiptUrl = receiptUrl;
                    deposit.ProcessedBy = processedBy;
                    deposit.RefundedAmount = 0;
                    deposit.UpdatedAt = DateTime.UtcNow;

                    // Sync with booking
                    if (booking != null)
                    {
                        booking.RefundStatus = RefundStatus.Withheld;
                    }

                    _unitOfWork.BookingSecurityDeposit.Update(deposit);
                    _unitOfWork.Booking.Update(booking);
                    _unitOfWork.Save();

                    _auditLog.Log("Booking", deposit.BookingId, "DepositWithheld",
                        $"Security deposit of {deposit.Amount:F3} OMR withheld");

                    _logger.LogInformation(
                        "Security deposit withheld. Booking: {BookingId}, Amount: {Amount} OMR, Reason: {Reason}",
                        deposit.BookingId, deposit.Amount, notes
                    );

                    TempData["success"] = $"Security deposit of {deposit.Amount:F3} OMR marked as withheld.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating security deposit refund status for deposit {DepositId}", depositId);
                TempData["Error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "حدث خطأ أثناء معالجة الاسترداد. يرجى المحاولة مرة أخرى." : "An error occurred while processing the refund. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// POST: /Booking/ProcessSecurityDepositRefund
        /// Processes the security deposit refund (20 OMR)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessSecurityDepositRefund(int bookingId)
        {
            try
            {
                // Get booking with payment details
                var booking = _unitOfWork.Booking.Get(
                    b => b.Id == bookingId,
                    includeProperties: "Payment"
                );

                if (booking == null)
                {
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على الحجز." : "Booking not found.";
                    return RedirectToAction("Index", "SecurityDepositRefund", new { area = "Admin" });
                }

                // Validate booking status
                if (booking.Status != BookingStatus.Confirmed && booking.Status != BookingStatus.Completed)
                {
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لا يمكن معالجة المبالغ المستردة إلا للحجوزات المؤكدة أو المكتملة." : "Only confirmed or Completed bookings can have refunds processed.";
                    return RedirectToAction("Index", "SecurityDepositRefund", new { area = "Admin" });
                }

                // Get the successful payment record
                var payment = _unitOfWork.Payment.Get(
                    p => p.BookingId == bookingId &&
                         (p.PaymentStatus == "Success" || p.PaymentStatus == "Successful") &&
                         string.IsNullOrEmpty(p.RefundReferenceNo) // Not already refunded
                );

                if (payment == null)
                {
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على دفعة مؤهلة للاسترداد أو تمت معالجتها بالفعل." : "No eligible payment found for refund or refund already processed.";
                    return RedirectToAction("Index", "SecurityDepositRefund", new { area = "Admin"});
                }

                // Validate refund amount
                const decimal SECURITY_DEPOSIT = 20m; // temp value till implementing the the actual dynamic value
                if (payment.Amount < SECURITY_DEPOSIT)
                {
                    TempData["error"] = $"Payment amount ({payment.Amount} OMR) is less than security deposit ({SECURITY_DEPOSIT} OMR).";
                    return RedirectToAction("Details", "Booking", new { area = "Admin", id = bookingId }); // Change redirect
                }

                // Generate unique refund reference
                string refundRefNo = $"REF{bookingId}{DateTime.UtcNow:yyyyMMddHHmmss}";

                // Process refund through SIPG
                var refundResponse = await _sipgService.ProcessRefundAsync(
                    payment.SipgTrackingId, // Use tracking ID from SIPG
                    SECURITY_DEPOSIT,
                    refundRefNo
                );

                if (refundResponse.Success)
                {
                    // Update payment record
                    payment.RefundReferenceNo = refundRefNo;
                    payment.RefundAmount = SECURITY_DEPOSIT;
                    payment.RefundDate = DateTime.UtcNow;
                    payment.RefundStatus = "Refunded";
                    payment.RefundReason = "Security deposit refund";
                    payment.UpdatedAt = DateTime.UtcNow;

                    _unitOfWork.Payment.Update(payment);
                    _unitOfWork.Save();

                    _logger.LogInformation(
                        "Security deposit refund processed successfully. Booking: {BookingId}, Amount: {Amount} OMR",
                        bookingId, SECURITY_DEPOSIT
                    );

                    TempData["success"] = $"Security deposit of {SECURITY_DEPOSIT} OMR refunded successfully!";
                }
                else
                {
                    // Log failure but still record the attempt
                    payment.RefundReferenceNo = refundRefNo;
                    payment.RefundAmount = SECURITY_DEPOSIT;
                    payment.RefundDate = DateTime.UtcNow;
                    payment.RefundStatus = "Failed";
                    payment.RefundReason = refundResponse.Reason;
                    payment.UpdatedAt = DateTime.UtcNow;

                    _unitOfWork.Payment.Update(payment);
                    _unitOfWork.Save();

                    _logger.LogError(
                        "Security deposit refund failed. Booking: {BookingId}, Reason: {Reason}, Code: {Code}",
                        bookingId, refundResponse.Reason, refundResponse.ErrorCode
                    );

                    TempData["error"] = $"Refund failed: {refundResponse.Reason}. Please try again or contact support.";
                }

                return RedirectToAction("Index", "SecurityDepositRefund", new { area = "Admin" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing security deposit refund for booking {BookingId}", bookingId);
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "حدث خطأ غير متوقع أثناء معالجة الاسترداد. يرجى المحاولة مرة أخرى." : "An unexpected error occurred while processing the refund. Please try again.";
                return RedirectToAction("Index", "SecurityDepositRefund", new { area = "Admin", id = bookingId });
            }
        }

        public IActionResult History(DateTime? startDate = null, DateTime? endDate = null,
                                    string searchTerm = null, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                // Start with base query
                var query = _unitOfWork.BookingSecurityDeposit.GetAll(includeProperties: "Booking,Booking.Chalet")
                    .Where(b => b.RefundedAt != null);

                // Apply date filters
                if (startDate.HasValue)
                {
                    query = query.Where(b => b.RefundedAt >= startDate.Value.Date);
                }
                if (endDate.HasValue)
                {
                    query = query.Where(b => b.RefundedAt <= endDate.Value.Date.AddDays(1));
                }

                // Apply search term filter if provided
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    query = query.Where(b =>
                        (b.Booking.Chalet != null && b.Booking.Chalet.Name.ToLower().Contains(searchTerm)) ||
                        (b.Booking.GuestName != null && b.Booking.GuestName.ToLower().Contains(searchTerm)) ||
                        (b.Booking.GuestPhone != null && b.Booking.GuestPhone.ToLower().Contains(searchTerm)) ||
                        (b.ProcessedBy != null && b.ProcessedBy.ToLower().Contains(searchTerm)) ||
                        (b.Notes != null && b.Notes.ToLower().Contains(searchTerm))
                    );
                }

                // Get total count for pagination
                int totalCount = query.Count();
                int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                // Ensure valid page number
                pageNumber = Math.Max(1, Math.Min(pageNumber, Math.Max(1, totalPages)));

                // Apply ordering and pagination
                var paginatedResults = query
                    .OrderByDescending(b => b.RefundedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                paginatedResults.ForEach(b =>
                {
                    if (b.RefundedAt.HasValue)
                        b.RefundedAt = ConvertToOmanTime(b.RefundedAt.Value);
                });

                // Create view model with pagination data
                var model = new SecurityDepositRefundHistoryVM
                {
                    RefundedDeposits = paginatedResults,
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
                _logger.LogError(ex, "Error occurred in SecurityDepositRefund History action");
                return View("Error", new ErrorViewModel { });
            }
        }

        private DateTime ConvertToOmanTime(DateTime utcDateTime)
        {
            return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, omanTimeZone);
        }

        #region API CALLS
        [HttpPost]
        public IActionResult GetPendingRefunds()
        {
            try
            {
                // Basic DataTables parameters
                var draw = int.Parse(Request.Form["draw"].FirstOrDefault() ?? "1");
                var start = int.Parse(Request.Form["start"].FirstOrDefault() ?? "0");
                var length = int.Parse(Request.Form["length"].FirstOrDefault() ?? "10");
                var searchValue = Request.Form["search[value]"].FirstOrDefault() ?? "";

                // Use the repository pattern instead of direct DB context access
                /*var pendingRefunds = _unitOfWork.Booking
                    .GetAll(b => b.Status == BookingStatus.Completed && b.RefundStatus == RefundStatus.Pending,
                           includeProperties: "Chalet", tracked: false);
                */
                var pendingRefunds =
                    from b in _unitOfWork.Booking.GetAll(
                        b => b.Status == BookingStatus.Completed &&
                             b.RefundStatus == RefundStatus.Pending,
                        includeProperties: "Chalet",
                        tracked: false)
                    where _unitOfWork.Payment.GetAll(
                        p => p.BookingId == b.Id &&
                             (p.PaymentStatus == "Success" || p.PaymentStatus == "Successful")
                        ).Any()
                    select b;

                // Apply search if provided
                if (!string.IsNullOrEmpty(searchValue))
                {
                    var searchLower = searchValue.ToLower();
                    pendingRefunds = pendingRefunds.Where(b =>
                        b.Id.ToString().Contains(searchLower) ||
                        b.GuestName.ToLower().Contains(searchLower) ||
                        b.GuestPhone.ToLower().Contains(searchLower) ||
                        b.Chalet.Name.ToLower().Contains(searchLower)
                    );
                }

                // Get total filtered count (for pagination info)
                var filteredCount = pendingRefunds.Count();

                // Apply sorting - default to checkout date desc
                var sortColumnIndex = int.Parse(Request.Form["order[0][column]"].FirstOrDefault() ?? "5");
                var sortDirection = Request.Form["order[0][dir]"].FirstOrDefault() ?? "desc";

                // Apply proper sorting based on column index
                pendingRefunds = sortColumnIndex switch
                {
                    0 => sortDirection == "asc" ? pendingRefunds.OrderBy(b => b.Id) : pendingRefunds.OrderByDescending(b => b.Id),
                    1 => sortDirection == "asc" ? pendingRefunds.OrderBy(b => b.Chalet.Name) : pendingRefunds.OrderByDescending(b => b.Chalet.Name),
                    2 => sortDirection == "asc" ? pendingRefunds.OrderBy(b => b.GuestName) : pendingRefunds.OrderByDescending(b => b.GuestName),
                    3 => sortDirection == "asc" ? pendingRefunds.OrderBy(b => b.GuestPhone) : pendingRefunds.OrderByDescending(b => b.GuestPhone),
                    4 => sortDirection == "asc" ? pendingRefunds.OrderBy(b => b.CheckInDate) : pendingRefunds.OrderByDescending(b => b.CheckInDate),
                    5 => sortDirection == "asc" ? pendingRefunds.OrderBy(b => b.CheckOutDate) : pendingRefunds.OrderByDescending(b => b.CheckOutDate),
                    6 => sortDirection == "asc" ? pendingRefunds.OrderBy(b => b.SecurityDepositAmount) : pendingRefunds.OrderByDescending(b => b.SecurityDepositAmount),
                    _ => sortDirection == "asc" ? pendingRefunds.OrderBy(b => b.CheckOutDate) : pendingRefunds.OrderByDescending(b => b.CheckOutDate),
                };

                // Get paginated & formatted results
                var results = pendingRefunds
                    .Skip(start)
                    .Take(length)
                    .Select(b => new
                    {
                        BookingId = b.Id,
                        GuestName = b.GuestName,
                        Phone = b.GuestPhone,
                        ChaletName = b.Chalet.Name,
                        CheckInDate = b.CheckInDate.ToString("yyyy-MM-dd"),
                        CheckOutDate = b.CheckOutDate.ToString("yyyy-MM-dd"),
                        SecurityDepositAmount = b.SecurityDepositAmount
                    })
                    .ToList();

                // DataTables expected response format
                return Json(new
                {
                    draw = draw,
                    recordsTotal = filteredCount,
                    recordsFiltered = filteredCount,
                    data = results
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching pending refunds");
                return Json(new { error = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult GetRefundDetails(int id)
        {
            try
            {
                var booking = _unitOfWork.Booking.Get(b => b.Id == id);

                if (booking == null)
                    return NotFound();

                var securityDeposit = _unitOfWork.BookingSecurityDeposit.Get(
                    d => d.BookingId == id);

                return Json(new
                {
                    bookingId = booking.Id,
                    securityDepositAmount = booking.SecurityDepositAmount,
                    guestPhone = booking.GuestPhone,
                    bankName = booking.BankName,
                    bankAccountNumber = booking.BankAccountNumber,
                    refundStatus = securityDeposit?.Status.ToString() ?? RefundStatus.Pending.ToString(), // Updated to use Status from deposit
                    notes = securityDeposit?.Notes ?? "",
                    processedBy = securityDeposit?.ProcessedBy ?? "",
                    refundedAt = securityDeposit?.RefundedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? "",

                    // NEW: SIPG refund fields
                    refundedAmount = securityDeposit?.RefundedAmount,
                    sipgRefundReferenceNo = securityDeposit?.SipgRefundReferenceNo ?? "",
                    sipgRefundStatus = securityDeposit?.SipgRefundStatus ?? "",
                    sipgRefundReason = securityDeposit?.SipgRefundReason ?? "",
                    sipgRefundErrorCode = securityDeposit?.SipgRefundErrorCode ?? "",
                    receiptUrl = securityDeposit?.ReceiptUrl ?? ""
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching refund details for ID: {BookingId}", id);
                return StatusCode(500, new { error = "An error occurred while fetching refund details." });
            }
        }

        [HttpGet]
        public IActionResult GetRefundHistoryDetails(int id)
        {
            try
            {
                var deposit = _unitOfWork.BookingSecurityDeposit.Get(
                    d => d.Id == id,
                    includeProperties: "Booking"
                );

                if (deposit == null)
                    return NotFound();

                return Json(new
                {
                    bookingId = deposit.BookingId,
                    depositAmount = deposit.Amount,
                    refundedAmount = deposit.RefundedAmount,
                    status = deposit.Status.ToString(),
                    processedBy = deposit.ProcessedBy,
                    refundedAt = deposit.RefundedAt?.ToString("dd MMM yyyy hh:mm tt"),
                    notes = deposit.Notes,
                    receiptUrl = deposit.ReceiptUrl,
                    sipgRefundReferenceNo = deposit.SipgRefundReferenceNo,
                    sipgRefundStatus = deposit.SipgRefundStatus,
                    sipgRefundReason = deposit.SipgRefundReason,
                    sipgRefundErrorCode = deposit.SipgRefundErrorCode
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching refund history details for deposit ID: {DepositId}", id);
                return StatusCode(500, new { error = "An error occurred while fetching details." });
            }
        }
        #endregion
    }
}