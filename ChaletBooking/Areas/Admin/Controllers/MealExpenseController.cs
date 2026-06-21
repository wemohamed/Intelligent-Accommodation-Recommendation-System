using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Web.ViewModels;
using ChaletBooking.Web.Services.Interface;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;
using X.PagedList.Extensions;
using X.PagedList.Mvc.Core;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator + "," + SD.Role_BookingCoordinator)]
    public class MealExpenseController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<MealExpenseController> _logger;
        private readonly IReportExportService _reportService;
        private readonly bool _isArabic;

        // Constants to replace magic strings
        private static class FilterOptions
        {
            public const string All = "All";
            public const string Unpaid = "Unpaid";
            public const string Paid = "Paid";
            public const string Restaurant = "restaurant";
            public const string Chalet = "chalet";
        }

        public MealExpenseController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment, ILogger<MealExpenseController> logger, IReportExportService reportService)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
            _reportService = reportService;
            _isArabic = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
        }

        /// <summary>
        /// GET: /Admin/MealExpense
        /// Main page for tracking unpaid meal/add-on selections.
        /// </summary>
        public IActionResult Index()
        {
            _logger.LogInformation("Admin accessed Meal Expense Tracking Index page.");

            var vm = new MealExpenseTrackingVM
            {
                StartDate = DateTime.Now.AddMonths(-1),
                EndDate = DateTime.Now,
                PaymentStatus = FilterOptions.Unpaid,
                Source = FilterOptions.All,
                MealType = "All"
            };

            PopulateFilterLists(vm);
            return View(vm);
        }

        /// <summary>
        /// GET: /Admin/MealExpense/PaymentHistory
        /// Displays the history of processed meal payments.
        /// </summary>
        public IActionResult PaymentHistory()
        {
            _logger.LogInformation("Admin accessed Meal Payment History page.");

            var vm = new MealPaymentHistoryVM
            {
                StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1),
                EndDate = DateTime.Now,
                Source = FilterOptions.All
            };

            PopulateFilterListsForHistory(vm);
            return View(vm);
        }

        #region API Calls

        /// <summary>
        /// GET: /Admin/MealExpense/GetUnpaidMealItems
        /// API endpoint to fetch unpaid meal/add-on selections based on filters.
        /// UPDATED: Added mealType parameter
        /// </summary>
        [HttpGet]
        public IActionResult GetUnpaidMealItems(
            int? chaletId = null,
            string source = FilterOptions.All,
            string paymentStatus = FilterOptions.Unpaid,
            string mealType = "All",
            string startDate = null,
            string endDate = null,
            int draw = 1,
            int start = 0,
            int length = 10,
            string sortColumn = "Date",
            string sortDirection = "desc")
        {
            try
            {
                // Validate date range
                if (!string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate))
                {
                    if (DateTime.TryParse(startDate, out DateTime startDateTime) &&
                        DateTime.TryParse(endDate, out DateTime endDateTime))
                    {
                        if (startDateTime > endDateTime)
                        {
                            return Json(new
                            {
                                draw = draw,
                                recordsFiltered = 0,
                                recordsTotal = 0,
                                data = new List<object>(),
                                error = "Start date cannot be after end date."
                            });
                        }
                    }
                }

                _logger.LogDebug("Fetching meal items. Filters - ChaletId: {ChaletId}, Source: {Source}, PaymentStatus: {PaymentStatus}, MealType: {MealType}, StartDate: {StartDate}, EndDate: {EndDate}",
                    chaletId, source, paymentStatus, mealType, startDate, endDate);

                var mealQuery = ApplyMealFilters(chaletId, source, paymentStatus, mealType, startDate, endDate);
                var addOnQuery = ApplyAddOnFilters(chaletId, source, paymentStatus, mealType, startDate, endDate);

                // FIXED: Pass source filter to CombineAndSortItems
                var combinedItems = CombineAndSortItems(mealQuery, addOnQuery, sortColumn, sortDirection, paymentStatus, mealType, source);

                // Calculate summary before pagination
                decimal totalExpenseAmount = combinedItems.Sum(item => (decimal)item.TotalExpense);
                decimal totalPaidAmount = combinedItems.Where(item => item.IsPaid).Sum(item => (decimal)item.TotalExpense);
                decimal totalUnpaidAmount = combinedItems.Where(item => !item.IsPaid).Sum(item => (decimal)item.TotalExpense);

                int uniqueItemsCount = combinedItems.Select(item => item.ItemName).Distinct().Count();

                // Apply pagination
                int recordsTotal = combinedItems.Count;
                var pagedItems = combinedItems.Skip(start).Take(length).ToList();

                var resultData = TransformForDataTable(pagedItems);

                _logger.LogDebug("Successfully fetched {Count} meal items.", resultData.Count);

                return Json(new
                {
                    draw = draw,
                    recordsFiltered = recordsTotal,
                    recordsTotal = recordsTotal,
                    data = resultData,
                    totalExpenseAmount = totalExpenseAmount,
                    totalPaidAmount = totalPaidAmount,
                    totalUnpaidAmount = totalUnpaidAmount,
                    uniqueItemsCount = uniqueItemsCount
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching meal items.");
                return Json(new
                {
                    draw = draw,
                    recordsFiltered = 0,
                    recordsTotal = 0,
                    data = new List<object>(),
                    error = "An error occurred while fetching data."
                });
            }
        }

        /// <summary>
        /// GET: /Admin/MealExpense/ProcessPayment?selectedMealIds=...&selectedAddOnIds=...
        /// Displays the form to process payment for selected unpaid items.
        /// </summary>
        [HttpGet]
        public IActionResult ProcessPayment(string selectedMealIds, string selectedAddOnIds)
        {
            if (string.IsNullOrWhiteSpace(selectedMealIds) && string.IsNullOrWhiteSpace(selectedAddOnIds))
            {
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم تحديد أي عناصر للدفع." : "No items selected for payment.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var vm = new ProcessMealPaymentVM
                {
                    SelectedMealSelectionIds = selectedMealIds ?? string.Empty,
                    SelectedAddOnSelectionIds = selectedAddOnIds ?? string.Empty,
                    PaymentDate = DateTime.Now,
                    PaymentMethod = "Cash"
                };

                // var mealIds = ParseIds(selectedMealIds);
                var mealTypeSelections = ParseMealTypeSelections(selectedMealIds);
                var addOnIds = ParseIds(selectedAddOnIds);

                vm.SelectedMealTypeInfo = mealTypeSelections;

                if (mealTypeSelections.Any())
                {
                    var mealSelectionIds = mealTypeSelections.Select(m => m.MealSelectionId).Distinct().ToList();
                    vm.MealSelections = _unitOfWork.BookingMealSelection.GetAll(
                        m => mealSelectionIds.Contains(m.Id) && !m.IsPaid,
                        includeProperties: "Booking,Booking.Chalet,BreakfastType,DinnerType",
                        tracked: false
                    ).ToList();
                }

                if (addOnIds.Any())
                {
                    vm.AddOnSelections = _unitOfWork.BookingAddOnSelection.GetAll(
                        a => addOnIds.Contains(a.Id) && !a.IsPaid,
                        includeProperties: "Booking,Booking.Chalet,AddOn",
                        tracked: false
                    ).ToList();
                }

                if (!vm.MealSelections.Any() && !vm.AddOnSelections.Any())
                {
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لا يوجد أي من العناصر المحددة صالحاً أو غير مدفوع." : "None of the selected items are valid or unpaid.";
                    return RedirectToAction(nameof(Index));
                }

                vm.TotalMealExpense = CalculateSelectedMealExpense(vm.MealSelections, mealTypeSelections);
                vm.TotalAddOnExpense = vm.AddOnSelections.Sum(a => a.AddOn.ExpensePerUnit * a.Quantity);
                vm.TotalAmount = vm.TotalMealExpense + vm.TotalAddOnExpense;

                // Validate total amount
                if (vm.TotalAmount <= 0)
                {
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "مبلغ الدفع غير صالح." : "Invalid payment amount.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogInformation("Prepared payment processing form for {MealCount} meals and {AddOnCount} add-ons. Total Amount: {TotalAmount}",
                    vm.MealSelections.Count, vm.AddOnSelections.Count, vm.TotalAmount);

                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error preparing payment processing form.");
                TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "حدث خطأ أثناء إعداد نموذج الدفع." : "An error occurred while preparing the payment form.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// POST: /Admin/MealExpense/ProcessPayment
        /// Handles the submission of the payment form with transaction management.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayment(ProcessMealPaymentVM model)
        {
            if (!ModelState.IsValid)
            {
                foreach (var key in ModelState.Keys)
                {
                    var state = ModelState[key];
                    if (state.Errors.Any())
                    {
                        _logger.LogWarning("ModelState error in ProcessPayment POST - Key: {Key}, Errors: {Errors}",
                            key, string.Join(", ", state.Errors.Select(e => e.ErrorMessage)));
                    }
                }
                return View(model);
            }

            // Additional validation
            if (model.TotalAmount <= 0)
            {
                ModelState.AddModelError(nameof(model.TotalAmount), "Payment amount must be greater than zero.");
                return View(model);
            }

            if (model.PaymentDate > DateTime.Now.Date)
            {
                ModelState.AddModelError(nameof(model.PaymentDate), "Payment date cannot be in the future.");
                return View(model);
            }

            try
            {
                var mealTypeSelections = ParseMealTypeSelections(model.SelectedMealSelectionIds);
                var addOnIds = ParseIds(model.SelectedAddOnSelectionIds);

                var mealIds = mealTypeSelections.Select(m => m.MealSelectionId).Distinct().ToList();

                // Ensure we have at least one valid ID
                if (!mealIds.Any() && !addOnIds.Any())
                {
                    ModelState.AddModelError("", "No valid items found for payment.");
                    return View(model);
                }

                List<BookingMealSelection> mealsToPay = new();
                List<BookingAddOnSelection> addOnsToPay = new();

                if (mealIds.Any())
                {
                    mealsToPay = _unitOfWork.BookingMealSelection.GetAll(
                        m => mealIds.Contains(m.Id) && !m.IsPaid,
                        includeProperties: "DinnerType,BreakfastType",
                        tracked: true
                    ).ToList();
                }

                if (addOnIds.Any())
                {
                    addOnsToPay = _unitOfWork.BookingAddOnSelection.GetAll(
                        a => addOnIds.Contains(a.Id) && !a.IsPaid,
                        includeProperties: "AddOn",
                        tracked: true
                    ).ToList();
                }

                if (!mealsToPay.Any() && !addOnsToPay.Any())
                {
                    ModelState.AddModelError("", "None of the selected items are valid or unpaid.");
                    return View(model);
                }

                // Handle receipt image upload with proper validation
                string receiptImagePath = null;
                if (model.ReceiptImage != null)
                {
                    receiptImagePath = await SaveReceiptImage(model.ReceiptImage);
                    if (string.IsNullOrEmpty(receiptImagePath))
                    {
                        ModelState.AddModelError("ReceiptImage", "Failed to upload receipt image.");
                        return View(model);
                    }
                }

                // Verify calculated amount matches actual items
                decimal calculatedTotal =
                    CalculateSelectedMealExpense(mealsToPay, mealTypeSelections)
                    + addOnsToPay.Sum(a => a.AddOn.ExpensePerUnit * a.Quantity);

                if (Math.Abs(calculatedTotal - model.TotalAmount) > 0.01m)
                {
                    ModelState.AddModelError("", "Payment amount doesn't match selected items total.");
                    return View(model);
                }

                var dinnerPayment = new DinnerPayment
                {
                    PaymentDate = model.PaymentDate.Date,
                    PaymentAmount = calculatedTotal,
                    PaymentNotes = model.PaymentNotes,
                    CreatedDate = DateTime.UtcNow,
                    PaymentMethod = model.PaymentMethod,
                    AddedBy = User.Identity?.Name?.Split('@')[0] ?? "Unknown",
                    ReceiptImagePath = receiptImagePath
                };

                _unitOfWork.DinnerPayment.Add(dinnerPayment);
                _unitOfWork.Save();

                int paymentId = dinnerPayment.Id;

                // Update items with payment information BookingMealSelection
                foreach (var meal in mealsToPay)
                {
                    // Find which specific meal types were selected for this meal record
                    var selectedMealTypes = mealTypeSelections.Where(m => m.MealSelectionId == meal.Id).ToList();

                    foreach (var selectedType in selectedMealTypes)
                    {
                        if (selectedType.MealType == "breakfast")
                        {
                            meal.IsBreakfastPaid = true;
                            meal.BreakfastPaymentDate = model.PaymentDate;
                            meal.BreakfastPaymentId = paymentId;
                        }
                        else if (selectedType.MealType == "dinner")
                        {
                            meal.IsDinnerPaid = true;
                            meal.DinnerPaymentDate = model.PaymentDate;
                            meal.DinnerPaymentId = paymentId;
                        }
                    }

                    // Update the legacy IsPaid field only if both meal types are paid (or if only one type exists)
                    bool hasBreakfast = meal.BreakfastTypeId.HasValue;
                    bool hasDinner = meal.DinnerTypeId.HasValue;

                    if (hasBreakfast && hasDinner)
                    {
                        // Both exist - mark as paid only if both are paid
                        meal.IsPaid = meal.IsBreakfastPaid && meal.IsDinnerPaid;
                        meal.PaymentDate = meal.IsPaid ? model.PaymentDate : (DateTime?)null;
                        meal.PaymentId = meal.IsPaid ? paymentId : (int?)null;
                    }
                    else if (hasBreakfast && !hasDinner)
                    {
                        // Only breakfast exists
                        meal.IsPaid = meal.IsBreakfastPaid;
                        meal.PaymentDate = meal.IsBreakfastPaid ? model.PaymentDate : (DateTime?)null;
                        meal.PaymentId = meal.IsBreakfastPaid ? paymentId : (int?)null;
                    }
                    else if (!hasBreakfast && hasDinner)
                    {
                        // Only dinner exists
                        meal.IsPaid = meal.IsDinnerPaid;
                        meal.PaymentDate = meal.IsDinnerPaid ? model.PaymentDate : (DateTime?)null;
                        meal.PaymentId = meal.IsDinnerPaid ? paymentId : (int?)null;
                    }
                }

                foreach (var addOn in addOnsToPay)
                {
                    addOn.IsPaid = true;
                    addOn.PaymentDate = model.PaymentDate;
                    addOn.PaymentId = paymentId;
                }

                _unitOfWork.Save();

                foreach (var meal in mealsToPay)
                {
                    _logger.LogInformation("FUCKFUCKFUCK Meal {MealId} persisted state: IsPaid={IsPaid}, PaymentDate={PaymentDate}, PaymentId={PaymentId}",
                        meal.Id, meal.IsPaid, meal.PaymentDate, meal.PaymentId);
                }

                _logger.LogInformation("Processed payment ID {PaymentId}. Updated {MealCount} meals and {AddOnCount} add-ons.",
                    paymentId, mealsToPay.Count, addOnsToPay.Count);

                TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تمت معالجة الدفع بنجاح!" : "Payment processed successfully!";
                return RedirectToAction(nameof(PaymentHistory));

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing meal payment.");
                ModelState.AddModelError("", "An error occurred while processing the payment. Please try again.");
                return View(model);
            }
        }

        /// <summary>
        /// GET: /Admin/MealExpense/GetPaymentHistory
        /// API endpoint to fetch payment history with filtering and pagination.
        /// </summary>
        [HttpGet]
        public IActionResult GetPaymentHistory(
            int? chaletId = null,
            string source = FilterOptions.All,
            string startDate = null,
            string endDate = null,
            int? page = 1,
            int pageSize = 10)
        {
            try
            {
                _logger.LogDebug("Fetching meal payment history. Filters - ChaletId: {ChaletId}, Source: {Source}, StartDate: {StartDate}, EndDate: {EndDate}",
                    chaletId, source, startDate, endDate);

                var query = _unitOfWork.DinnerPayment.GetAll().AsQueryable();

                // Date filters
                if (DateTime.TryParse(startDate, out DateTime startDateTime))
                {
                    query = query.Where(p => p.PaymentDate >= startDateTime.Date);
                }
                if (DateTime.TryParse(endDate, out DateTime endDateTime))
                {
                    endDateTime = endDateTime.Date.AddDays(1).AddTicks(-1);
                    query = query.Where(p => p.PaymentDate <= endDateTime);
                }

                // FIXED: Filter by chalet if specified
                if (chaletId.HasValue && chaletId.Value > 0)
                {
                    // Get payment IDs that have items related to this chalet
                    var mealPaymentIds = _unitOfWork.BookingMealSelection.GetAll(
                        m => m.Booking.ChaletId == chaletId.Value &&
                             (m.BreakfastPaymentId.HasValue || m.DinnerPaymentId.HasValue),
                        tracked: false
                    ).Select(m => new[] { m.BreakfastPaymentId, m.DinnerPaymentId })
                     .SelectMany(ids => ids)
                     .Where(id => id.HasValue)
                     .Select(id => id.Value)
                     .Distinct()
                     .ToList();

                    var addOnPaymentIds = _unitOfWork.BookingAddOnSelection.GetAll(
                        a => a.Booking.ChaletId == chaletId.Value && a.PaymentId.HasValue,
                        tracked: false
                    ).Select(a => a.PaymentId.Value)
                     .Distinct()
                     .ToList();

                    var allPaymentIds = mealPaymentIds.Union(addOnPaymentIds).ToList();

                    if (allPaymentIds.Any())
                    {
                        query = query.Where(p => allPaymentIds.Contains(p.Id));
                    }
                    else
                    {
                        // No payments found for this chalet
                        query = query.Where(p => false);
                    }
                }

                // FIXED: Filter by source if specified
                if (!string.IsNullOrEmpty(source) && source != FilterOptions.All)
                {
                    // Get payment IDs that have items from this source
                    var mealPaymentIds = _unitOfWork.BookingMealSelection.GetAll(
                        m => (m.BreakfastTypeId.HasValue && m.BreakfastType.Source == source && m.BreakfastPaymentId.HasValue) ||
                             (m.DinnerTypeId.HasValue && m.DinnerType.Source == source && m.DinnerPaymentId.HasValue),
                        includeProperties: "BreakfastType,DinnerType",
                        tracked: false
                    ).Select(m => new[] { m.BreakfastPaymentId, m.DinnerPaymentId })
                     .SelectMany(ids => ids)
                     .Where(id => id.HasValue)
                     .Select(id => id.Value)
                     .Distinct()
                     .ToList();

                    var addOnPaymentIds = _unitOfWork.BookingAddOnSelection.GetAll(
                        a => a.AddOn.Source == source && a.PaymentId.HasValue,
                        includeProperties: "AddOn",
                        tracked: false
                    ).Select(a => a.PaymentId.Value)
                     .Distinct()
                     .ToList();

                    var allPaymentIds = mealPaymentIds.Union(addOnPaymentIds).ToList();

                    if (allPaymentIds.Any())
                    {
                        query = query.Where(p => allPaymentIds.Contains(p.Id));
                    }
                    else
                    {
                        // No payments found for this source
                        query = query.Where(p => false);
                    }
                }

                query = query.OrderByDescending(p => p.PaymentDate);

                var pageNumber = page ?? 1;
                var pagedPayments = query.ToPagedList(pageNumber, pageSize);

                var resultData = pagedPayments.Select(p => new
                {
                    id = p.Id,
                    paymentDate = p.PaymentDate.ToString("yyyy-MM-dd"),
                    paymentAmount = p.PaymentAmount.ToString("F3", CultureInfo.InvariantCulture),
                    paymentMethod = p.PaymentMethod,
                    addedBy = p.AddedBy,
                    receiptImagePath = p.ReceiptImagePath,
                    createdDate = p.CreatedDate.ToString("yyyy-MM-dd")
                }).ToList();

                _logger.LogDebug("Successfully fetched payment history page {PageNumber}. Items: {ItemCount}", pageNumber, resultData.Count);

                return Json(new
                {
                    payments = resultData,
                    metaData = new
                    {
                        PageNumber = pagedPayments.PageNumber,
                        PageSize = pagedPayments.PageSize,
                        TotalItemCount = pagedPayments.TotalItemCount,
                        PageCount = pagedPayments.PageCount
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching meal payment history.");
                return Json(new { error = "An error occurred while fetching payment history." });
            }
        }

        /// <summary>
        /// GET: /Admin/MealExpense/GetPaymentDetails?paymentId=...
        /// API endpoint to fetch detailed information for a specific payment.
        /// FIXED: Now correctly identifies which meal types were paid
        /// </summary>
        [HttpGet]
        public IActionResult GetPaymentDetails(int paymentId)
        {
            try
            {
                var payment = _unitOfWork.DinnerPayment.Get(p => p.Id == paymentId);
                if (payment == null)
                {
                    return NotFound(new { error = "Payment not found." });
                }

                var mealSelections = _unitOfWork.BookingMealSelection.GetAll(
                    m => m.BreakfastPaymentId == paymentId || m.DinnerPaymentId == paymentId,
                    includeProperties: "Booking,Booking.Chalet,BreakfastType,DinnerType",
                    tracked: false
                ).ToList();

                var addOnSelections = _unitOfWork.BookingAddOnSelection.GetAll(
                    a => a.PaymentId == paymentId,
                    includeProperties: "Booking,Booking.Chalet,AddOn",
                    tracked: false
                ).ToList();

                // FIXED: Create a typed list instead of using anonymous objects
                var allDetails = new List<object>();

                // Add breakfast items
                foreach (var m in mealSelections)
                {
                    if (m.BreakfastPaymentId == paymentId && m.BreakfastType != null)
                    {
                        allDetails.Add(new
                        {
                            id = $"breakfast_{m.Id}",
                            itemCategory = "Breakfast",
                            date = m.Date.ToString("yyyy-MM-dd"),
                            itemName = _isArabic ? m.BreakfastType.NameAr : m.BreakfastType.Name,
                            itemSource = m.BreakfastType.Source,
                            itemSourceDisplay = m.BreakfastType.Source == FilterOptions.Restaurant ?
                                (_isArabic ? "مطعم" : "Restaurant") :
                                (_isArabic ? "شاليه" : "Chalet"),
                            expensePerUnit = m.BreakfastType.ExpensePerUnit,
                            quantity = 1,
                            totalExpense = m.BreakfastType.ExpensePerUnit,
                            chaletName = _isArabic ? (m.Booking?.Chalet?.NameAr ?? "Unknown") : (m.Booking?.Chalet?.Name ?? "Unknown"),
                            guestName = m.Booking?.GuestName ?? "Unknown",
                            bookingId = m.BookingId
                        });
                    }

                    if (m.DinnerPaymentId == paymentId && m.DinnerType != null)
                    {
                        allDetails.Add(new
                        {
                            id = $"dinner_{m.Id}",
                            itemCategory = "Dinner",
                            date = m.Date.ToString("yyyy-MM-dd"),
                            itemName = _isArabic ? m.DinnerType.NameAr : m.DinnerType.Name,
                            itemSource = m.DinnerType.Source,
                            itemSourceDisplay = m.DinnerType.Source == FilterOptions.Restaurant ?
                                (_isArabic ? "مطعم" : "Restaurant") :
                                (_isArabic ? "شاليه" : "Chalet"),
                            expensePerUnit = m.DinnerType.ExpensePerUnit,
                            quantity = 1,
                            totalExpense = m.DinnerType.ExpensePerUnit,
                            chaletName = _isArabic ? (m.Booking?.Chalet?.NameAr ?? "Unknown") : (m.Booking?.Chalet?.Name ?? "Unknown"),
                            guestName = m.Booking?.GuestName ?? "Unknown",
                            bookingId = m.BookingId
                        });
                    }
                }

                // Add add-on items
                foreach (var a in addOnSelections)
                {
                    allDetails.Add(new
                    {
                        id = a.Id.ToString(),
                        itemCategory = "AddOn",
                        date = a.Date.ToString("yyyy-MM-dd"),
                        itemName = _isArabic ? (a.AddOn?.NameAr ?? "Unknown") : (a.AddOn?.Name ?? "Unknown"),
                        itemSource = a.AddOn?.Source ?? "unknown",
                        itemSourceDisplay = a.AddOn?.Source == FilterOptions.Restaurant ?
                            (_isArabic ? "مطعم" : "Restaurant") :
                            (_isArabic ? "شاليه" : "Chalet"),
                        expensePerUnit = a.AddOn?.ExpensePerUnit ?? 0,
                        quantity = a.Quantity,
                        totalExpense = (a.AddOn?.ExpensePerUnit ?? 0) * a.Quantity,
                        chaletName = _isArabic ? (a.Booking?.Chalet?.NameAr ?? "Unknown") : (a.Booking?.Chalet?.Name ?? "Unknown"),
                        guestName = a.Booking?.GuestName ?? "Unknown",
                        bookingId = a.BookingId
                    });
                }

                // FIXED: Calculate totals by manually iterating
                decimal calculatedTotalExpense = 0;
                foreach (dynamic item in allDetails)
                {
                    calculatedTotalExpense += item.totalExpense;
                }

                var result = new
                {
                    payment = new
                    {
                        id = payment.Id,
                        paymentDate = payment.PaymentDate.ToString("yyyy-MM-dd"),
                        paymentAmount = payment.PaymentAmount.ToString("F3", CultureInfo.InvariantCulture),
                        paymentMethod = payment.PaymentMethod,
                        addedBy = payment.AddedBy,
                        paymentNotes = payment.PaymentNotes,
                        receiptImagePath = payment.ReceiptImagePath,
                        createdDate = payment.CreatedDate.ToString("yyyy-MM-dd")
                    },
                    items = allDetails,
                    totalItems = allDetails.Count,
                    totalExpense = calculatedTotalExpense
                };

                _logger.LogDebug("Fetched details for payment ID {PaymentId}. Items: {ItemCount}", paymentId, allDetails.Count);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching details for payment ID {PaymentId}.", paymentId);
                return Json(new { error = "An error occurred while fetching payment details." });
            }
        }
        #endregion

        #region Helper Methods 

        /// <summary>
        /// Apply filters to meal selections query
        /// UPDATED: Added mealType parameter and improved payment status filtering
        /// </summary>
        private IQueryable<BookingMealSelection> ApplyMealFilters(
            int? chaletId,
            string source,
            string paymentStatus,
            string mealType,
            string startDate,
            string endDate)
        {
            var query = _unitOfWork.BookingMealSelection
                .GetAll(b => b.Booking.Status == BookingStatus.Completed,
                includeProperties: "Booking,Booking.Chalet,BreakfastType,DinnerType",
                tracked: false)
                .AsQueryable();

            // Date filters
            if (DateTime.TryParse(startDate, out DateTime startDateTime))
            {
                query = query.Where(m => m.Date >= startDateTime.Date);
            }
            if (DateTime.TryParse(endDate, out DateTime endDateTime))
            {
                endDateTime = endDateTime.Date.AddDays(1).AddTicks(-1);
                query = query.Where(m => m.Date <= endDateTime);
            }

            // Chalet filter
            if (chaletId.HasValue && chaletId.Value > 0)
            {
                query = query.Where(m => m.Booking.ChaletId == chaletId.Value);
            }

            // NEW: Meal Type filter
            if (!string.IsNullOrEmpty(mealType) && mealType != "All")
            {
                if (mealType == "Breakfast")
                {
                    query = query.Where(m => m.BreakfastTypeId != null);
                }
                else if (mealType == "Dinner")
                {
                    query = query.Where(m => m.DinnerTypeId != null);
                }
                // If "AddOn", this query returns empty (handled in CombineAndSortItems)
            }

            // Source filter
            if (!string.IsNullOrEmpty(source) && source != FilterOptions.All)
            {
                query = query.Where(m =>
                    (m.BreakfastTypeId != null && m.BreakfastType.Source == source) ||
                    (m.DinnerTypeId != null && m.DinnerType.Source == source)
                );
            }

            // Payment status filter - meals that have at least one component matching the status
            bool showUnpaid = paymentStatus == FilterOptions.Unpaid || paymentStatus == FilterOptions.All;
            bool showPaid = paymentStatus == FilterOptions.Paid || paymentStatus == FilterOptions.All;

            if (showUnpaid && !showPaid)
            {
                // Show meals that have at least one unpaid component
                query = query.Where(m =>
                    (m.BreakfastTypeId != null && !m.IsBreakfastPaid) ||
                    (m.DinnerTypeId != null && !m.IsDinnerPaid)
                );
            }
            else if (!showUnpaid && showPaid)
            {
                // Show meals that have at least one paid component
                query = query.Where(m =>
                    (m.BreakfastTypeId != null && m.IsBreakfastPaid) ||
                    (m.DinnerTypeId != null && m.IsDinnerPaid)
                );
            }
            // If showAll, no filter needed

            return query;
        }

        /// <summary>
        /// Apply filters to add-on selections query
        /// UPDATED: Added mealType parameter
        /// </summary>
        private IQueryable<BookingAddOnSelection> ApplyAddOnFilters(
            int? chaletId,
            string source,
            string paymentStatus,
            string mealType,
            string startDate,
            string endDate)
        {
            // NEW: If filtering for Breakfast or Dinner only, return empty query for add-ons
            if (!string.IsNullOrEmpty(mealType) && mealType != "All" && mealType != "AddOn")
            {
                return Enumerable.Empty<BookingAddOnSelection>().AsQueryable();
            }

            var query = _unitOfWork.BookingAddOnSelection
                .GetAll(b => b.Booking.Status == BookingStatus.Completed,
                includeProperties: "Booking,Booking.Chalet,AddOn",
                tracked: false)
                .AsQueryable();

            // Date filters
            if (DateTime.TryParse(startDate, out DateTime startDateTime))
            {
                query = query.Where(a => a.Date >= startDateTime.Date);
            }
            if (DateTime.TryParse(endDate, out DateTime endDateTime))
            {
                endDateTime = endDateTime.Date.AddDays(1).AddTicks(-1);
                query = query.Where(a => a.Date <= endDateTime);
            }

            // Chalet filter
            if (chaletId.HasValue && chaletId.Value > 0)
            {
                query = query.Where(a => a.Booking.ChaletId == chaletId.Value);
            }

            // Source filter
            if (!string.IsNullOrEmpty(source) && source != FilterOptions.All)
            {
                query = query.Where(a => a.AddOn.Source == source);
            }

            // Payment status filter
            bool showUnpaid = paymentStatus == FilterOptions.Unpaid || paymentStatus == FilterOptions.All;
            bool showPaid = paymentStatus == FilterOptions.Paid || paymentStatus == FilterOptions.All;

            if (showUnpaid && !showPaid)
            {
                query = query.Where(a => !a.IsPaid);
            }
            else if (!showUnpaid && showPaid)
            {
                query = query.Where(a => a.IsPaid);
            }

            return query;
        }

        /// <summary>
        /// Combine meal and add-on items into a single sorted list
        /// FIXED: Now filters individual meal types based on payment status
        /// UPDATED: Added paymentStatusFilter and mealTypeFilter parameters
        /// </summary>
        private List<dynamic> CombineAndSortItems(
            IQueryable<BookingMealSelection> mealQuery,
            IQueryable<BookingAddOnSelection> addOnQuery,
            string sortColumn,
            string sortDirection,
            string paymentStatusFilter,
            string mealTypeFilter,
            string sourceFilter = "All")
        {
            var mealItems = new List<dynamic>();

            // Determine what to show based on payment filter
            bool showUnpaid = paymentStatusFilter == FilterOptions.Unpaid || paymentStatusFilter == FilterOptions.All;
            bool showPaid = paymentStatusFilter == FilterOptions.Paid || paymentStatusFilter == FilterOptions.All;

            // Determine which meal types to show
            bool showBreakfast = mealTypeFilter == "All" || mealTypeFilter == "Breakfast";
            bool showDinner = mealTypeFilter == "All" || mealTypeFilter == "Dinner";
            bool showAddOn = mealTypeFilter == "All" || mealTypeFilter == "AddOn";

            // Process meal selections
            foreach (var m in mealQuery.ToList())
            {
                // Add breakfast ONLY if all conditions match
                if (m.BreakfastTypeId.HasValue && m.BreakfastType != null && showBreakfast)
                {
                    bool paymentMatches = (showUnpaid && !m.IsBreakfastPaid) || (showPaid && m.IsBreakfastPaid);

                    // FIXED: Check source filter for this specific meal type
                    bool sourceMatches = string.IsNullOrEmpty(sourceFilter) ||
                                         sourceFilter == FilterOptions.All ||
                                         m.BreakfastType.Source == sourceFilter;

                    if (paymentMatches && sourceMatches)
                    {
                        mealItems.Add(new
                        {
                            Id = $"breakfast_{m.Id}",
                            MealSelectionId = m.Id,
                            ItemCategory = "breakfast",
                            Date = m.Date,
                            CheckOutDate = m.Booking.CheckOutDate,
                            ChaletName = _isArabic ? m.Booking.Chalet.NameAr : m.Booking.Chalet.Name,
                            ChaletId = m.Booking.ChaletId,
                            GuestName = m.Booking.GuestName,
                            ItemName = _isArabic ? m.BreakfastType.NameAr : m.BreakfastType.Name,
                            ItemSource = m.BreakfastType.Source,
                            ExpensePerUnit = m.BreakfastType.ExpensePerUnit,
                            Quantity = 1,
                            TotalExpense = m.BreakfastType.ExpensePerUnit,
                            IsPaid = m.IsBreakfastPaid,
                            PaymentDate = m.BreakfastPaymentDate,
                            PaymentId = m.BreakfastPaymentId,
                            BookingId = m.BookingId,
                            IsAddOn = false
                        });
                    }
                }

                // Add dinner ONLY if all conditions match
                if (m.DinnerTypeId.HasValue && m.DinnerType != null && showDinner)
                {
                    bool paymentMatches = (showUnpaid && !m.IsDinnerPaid) || (showPaid && m.IsDinnerPaid);

                    // FIXED: Check source filter for this specific meal type
                    bool sourceMatches = string.IsNullOrEmpty(sourceFilter) ||
                                         sourceFilter == FilterOptions.All ||
                                         m.DinnerType.Source == sourceFilter;

                    if (paymentMatches && sourceMatches)
                    {
                        mealItems.Add(new
                        {
                            Id = $"dinner_{m.Id}",
                            MealSelectionId = m.Id,
                            ItemCategory = "dinner",
                            Date = m.Date,
                            CheckOutDate = m.Booking.CheckOutDate,
                            ChaletName = _isArabic ? m.Booking.Chalet.NameAr : m.Booking.Chalet.Name,
                            ChaletId = m.Booking.ChaletId,
                            GuestName = m.Booking.GuestName,
                            ItemName = _isArabic ? m.DinnerType.NameAr : m.DinnerType.Name,
                            ItemSource = m.DinnerType.Source,
                            ExpensePerUnit = m.DinnerType.ExpensePerUnit,
                            Quantity = 1,
                            TotalExpense = m.DinnerType.ExpensePerUnit,
                            IsPaid = m.IsDinnerPaid,
                            PaymentDate = m.DinnerPaymentDate,
                            PaymentId = m.DinnerPaymentId,
                            BookingId = m.BookingId,
                            IsAddOn = false
                        });
                    }
                }
            }

            // Process add-ons
            if (showAddOn)
            {
                foreach (var a in addOnQuery.ToList())
                {
                    bool paymentMatches = (showUnpaid && !a.IsPaid) || (showPaid && a.IsPaid);

                    // FIXED: Check source filter for add-ons too
                    bool sourceMatches = string.IsNullOrEmpty(sourceFilter) ||
                                         sourceFilter == FilterOptions.All ||
                                         a.AddOn.Source == sourceFilter;

                    if (paymentMatches && sourceMatches)
                    {
                        mealItems.Add(new
                        {
                            Id = a.Id.ToString(),
                            MealSelectionId = (int?)null,
                            ItemCategory = "AddOn",
                            Date = a.Date,
                            CheckOutDate = a.Booking.CheckOutDate,
                            ChaletName = _isArabic ? a.Booking.Chalet.NameAr : a.Booking.Chalet.Name,
                            ChaletId = a.Booking.ChaletId,
                            GuestName = a.Booking.GuestName,
                            ItemName = _isArabic ? a.AddOn.NameAr : a.AddOn.Name,
                            ItemSource = a.AddOn.Source,
                            ExpensePerUnit = a.AddOn.ExpensePerUnit,
                            Quantity = a.Quantity,
                            TotalExpense = a.AddOn.ExpensePerUnit * a.Quantity,
                            IsPaid = a.IsPaid,
                            PaymentDate = a.PaymentDate,
                            PaymentId = a.PaymentId,
                            BookingId = a.BookingId,
                            IsAddOn = true
                        });
                    }
                }
            }

            var combinedItems = mealItems.AsEnumerable();

            // Apply sorting
            bool isAscending = sortDirection?.ToLower() == "asc";
            switch ((sortColumn ?? "date").ToLower())
            {
                case "itemcategory":
                    combinedItems = isAscending ? combinedItems.OrderBy(i => i.ItemCategory) : combinedItems.OrderByDescending(i => i.ItemCategory);
                    break;
                case "date":
                    combinedItems = isAscending ? combinedItems.OrderBy(i => i.Date) : combinedItems.OrderByDescending(i => i.Date);
                    break;
                case "checkoutdate":
                    combinedItems = isAscending ? combinedItems.OrderBy(i => i.CheckOutDate) : combinedItems.OrderByDescending(i => i.CheckOutDate);
                    break;
                case "chaletname":
                    combinedItems = isAscending ? combinedItems.OrderBy(i => i.ChaletName) : combinedItems.OrderByDescending(i => i.ChaletName);
                    break;
                case "guestname":
                    combinedItems = isAscending ? combinedItems.OrderBy(i => i.GuestName) : combinedItems.OrderByDescending(i => i.GuestName);
                    break;
                case "itemname":
                    combinedItems = isAscending ? combinedItems.OrderBy(i => i.ItemName) : combinedItems.OrderByDescending(i => i.ItemName);
                    break;
                case "itemsource":
                    combinedItems = isAscending ? combinedItems.OrderBy(i => i.ItemSource) : combinedItems.OrderByDescending(i => i.ItemSource);
                    break;
                case "quantity":
                    combinedItems = isAscending ? combinedItems.OrderBy(i => i.Quantity) : combinedItems.OrderByDescending(i => i.Quantity);
                    break;
                case "totalexpense":
                    combinedItems = isAscending ? combinedItems.OrderBy(i => i.TotalExpense) : combinedItems.OrderByDescending(i => i.TotalExpense);
                    break;
                case "ispaid":
                    combinedItems = isAscending ? combinedItems.OrderBy(i => i.IsPaid) : combinedItems.OrderByDescending(i => i.IsPaid);
                    break;
                default:
                    combinedItems = combinedItems.OrderByDescending(i => i.Date);
                    break;
            }

            return combinedItems.ToList<dynamic>();
        }

        private List<object> TransformForDataTable(List<dynamic> items)
        {
            return items.Select(item => new
            {
                DT_RowId = $"{item.ItemCategory}_{item.Id}",
                id = item.Id, // This will be "breakfast_123", "dinner_123", or "456" for addons
                mealSelectionId = item.MealSelectionId, // Original BookingMealSelection ID for backend
                itemCategory = item.ItemCategory,
                date = item.Date.ToString("yyyy-MM-dd"),
                chaletName = item.ChaletName,
                chaletId = item.ChaletId,
                guestName = item.GuestName,
                itemName = item.ItemName,
                itemSource = item.ItemSource,
                itemSourceDisplay = item.ItemSource == FilterOptions.Restaurant ?
                    (_isArabic ? "مطعم" : "Restaurant") :
                    (_isArabic ? "شاليه" : "Chalet"),
                expensePerUnit = item.ExpensePerUnit.ToString("F3", CultureInfo.InvariantCulture),
                quantity = item.Quantity,
                totalExpense = item.TotalExpense.ToString("F3", CultureInfo.InvariantCulture),
                isPaid = item.IsPaid,
                paymentDate = item.PaymentDate?.ToString("yyyy-MM-dd"),
                paymentId = item.PaymentId,
                bookingId = item.BookingId
            }).Cast<object>().ToList();
        }

        /// <summary>
        /// Populate filter dropdown lists
        /// UPDATED: Added MealTypeList
        /// </summary>
        private void PopulateFilterLists(MealExpenseTrackingVM vm)
        {
            var chalets = _unitOfWork.Chalet.GetAll(tracked: false).ToList();
            vm.ChaletList = chalets.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = _isArabic ? c.NameAr : c.Name
            }).ToList();

            vm.SourceList = new List<SelectListItem>
            {
                new SelectListItem { Value = FilterOptions.All, Text = _isArabic ? "الجميع" : "All" },
                new SelectListItem { Value = FilterOptions.Chalet, Text = _isArabic ? "شاليه" : "Chalet" },
                new SelectListItem { Value = FilterOptions.Restaurant, Text = _isArabic ? "مطعم" : "Restaurant" }
            };

            vm.PaymentStatuses = new List<SelectListItem>
            {
                new SelectListItem { Value = FilterOptions.All, Text = _isArabic ? "الجميع" : "All" },
                new SelectListItem { Value = FilterOptions.Unpaid, Text = _isArabic ? "غير مدفوع" : "Unpaid" },
                new SelectListItem { Value = FilterOptions.Paid, Text = _isArabic ? "مدفوع" : "Paid" }
            };

                    // NEW: Meal Type filter
            vm.MealTypeList = new List<SelectListItem>
            {
                new SelectListItem { Value = "All", Text = _isArabic ? "الجميع" : "All" },
                new SelectListItem { Value = "Breakfast", Text = _isArabic ? "فطور" : "Breakfast" },
                new SelectListItem { Value = "Dinner", Text = _isArabic ? "عشاء" : "Dinner" },
                new SelectListItem { Value = "AddOn", Text = _isArabic ? "إضافات" : "Add-Ons" }
            };
        }

        private void PopulateFilterListsForHistory(MealPaymentHistoryVM vm)
        {
            var chalets = _unitOfWork.Chalet.GetAll(tracked: false).ToList();
            vm.ChaletList = chalets.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = _isArabic ? c.NameAr : c.Name
            }).ToList();

            vm.SourceList = new List<SelectListItem>
            {
                new SelectListItem { Value = FilterOptions.All, Text = _isArabic ? "الجميع" : "All" },
                new SelectListItem { Value = FilterOptions.Chalet, Text = _isArabic ? "شاليه" : "Chalet" },
                new SelectListItem { Value = FilterOptions.Restaurant, Text = _isArabic ? "مطعم" : "Restaurant" }
            };
        }

        private List<int> ParseIds(string idsString)
        {
            if (string.IsNullOrWhiteSpace(idsString))
                return new List<int>();

            return idsString.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(idStr => int.TryParse(idStr.Trim(), out int id) ? id : (int?)null)
                            .Where(id => id.HasValue)
                            .Select(id => id.Value)
                            .ToList();
        }

        private async Task<string> SaveReceiptImage(IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                return null;

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                _logger.LogWarning("Invalid receipt image file type: {Extension}", extension);
                return null;
            }

            if (imageFile.Length > (5 * 1024 * 1024)) // 5MB limit
            {
                _logger.LogWarning("Receipt image file size exceeds limit: {Size} bytes", imageFile.Length);
                return null;
            }

            // Additional security: Validate actual file content
            try
            {
                using var stream = imageFile.OpenReadStream();
                using var image = System.Drawing.Image.FromStream(stream);
                // If we reach here, it's a valid image
            }
            catch (Exception)
            {
                _logger.LogWarning("Invalid image file content for receipt upload");
                return null;
            }

            var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "receipts");
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadPath, fileName);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }
                _logger.LogInformation("Receipt image saved successfully: {FileName}", fileName);
                return $"/images/receipts/{fileName}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving receipt image: {FileName}", fileName);
                return null;
            }
        }

        private string GetMealItemName(BookingMealSelection meal)
        {
            if (meal.DinnerTypeId.HasValue && meal.DinnerType != null)
                return _isArabic ? meal.DinnerType.NameAr : meal.DinnerType.Name;

            if (meal.BreakfastTypeId.HasValue && meal.BreakfastType != null)
                return _isArabic ? meal.BreakfastType.NameAr : meal.BreakfastType.Name;

            return "Unknown Meal";
        }

        private string GetMealItemSource(BookingMealSelection meal)
        {
            if (meal.DinnerTypeId.HasValue && meal.DinnerType != null)
                return meal.DinnerType.Source;

            if (meal.BreakfastTypeId.HasValue && meal.BreakfastType != null)
                return meal.BreakfastType.Source;

            return "unknown";
        }

        // NEW METHOD: Calculate total expense for a meal selection (breakfast + dinner)
        private decimal GetTotalMealItemExpense(BookingMealSelection meal)
        {
            decimal total = 0;

            if (meal.DinnerTypeId.HasValue && meal.DinnerType != null)
                total += meal.DinnerType.ExpensePerUnit;

            if (meal.BreakfastTypeId.HasValue && meal.BreakfastType != null)
                total += meal.BreakfastType.ExpensePerUnit;

            return total;
        }
        // Old method
        private decimal GetMealItemExpense(BookingMealSelection meal)
        {
            if (meal.DinnerTypeId.HasValue && meal.DinnerType != null)
                return meal.DinnerType.ExpensePerUnit;

            if (meal.BreakfastTypeId.HasValue && meal.BreakfastType != null)
                return meal.BreakfastType.ExpensePerUnit;

            return 0m;
        }
        private List<(int MealSelectionId, string MealType)> ParseMealTypeSelections(string mealIdsString)
        {
            var result = new List<(int MealSelectionId, string MealType)>();

            if (string.IsNullOrWhiteSpace(mealIdsString))
                return result;

            var mealIds = mealIdsString.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var mealId in mealIds)
            {
                var parts = mealId.Trim().Split('_');
                if (parts.Length == 2 && int.TryParse(parts[1], out int id))
                {
                    result.Add((id, parts[0].ToLower())); // breakfast_123 -> (123, "breakfast")
                }
            }

            return result;
        }

        // Calculate expense only for selected meal types
        private decimal CalculateSelectedMealExpense(
            List<BookingMealSelection> mealSelections,
            List<(int MealSelectionId, string MealType)> selectedTypes)
        {
            decimal total = 0;

            foreach (var selection in selectedTypes)
            {
                var mealRecord = mealSelections.FirstOrDefault(m => m.Id == selection.MealSelectionId);
                if (mealRecord != null)
                {
                    if (selection.MealType == "breakfast" && mealRecord.BreakfastType != null)
                        total += mealRecord.BreakfastType.ExpensePerUnit;
                    else if (selection.MealType == "dinner" && mealRecord.DinnerType != null)
                        total += mealRecord.DinnerType.ExpensePerUnit;
                }
            }

            return total;
        }
        #endregion

        #region Report Export

        [HttpGet]
        public IActionResult ExportExcel(int? chaletId = null, string source = "All", string paymentStatus = "All", string mealType = "All", string startDate = null, string endDate = null)
        {
            var data = BuildMealExpenseReportData(chaletId, source, paymentStatus, mealType, startDate, endDate);
            var bytes = _reportService.GenerateMealExpenseExcel(data);
            var fileName = $"MealExpenses_{paymentStatus}_{data.Metadata.PeriodStart}_{data.Metadata.PeriodEnd}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet]
        public IActionResult ExportPdf(int? chaletId = null, string source = "All", string paymentStatus = "All", string mealType = "All", string startDate = null, string endDate = null)
        {
            var data = BuildMealExpenseReportData(chaletId, source, paymentStatus, mealType, startDate, endDate);
            var bytes = _reportService.GenerateMealExpensePdf(data);
            var fileName = $"MealExpenses_{paymentStatus}_{data.Metadata.PeriodStart}_{data.Metadata.PeriodEnd}.pdf";
            return File(bytes, "application/pdf", fileName);
        }

        private MealExpenseReportData BuildMealExpenseReportData(int? chaletId, string source, string paymentStatus, string mealType, string startDate, string endDate)
        {
            var mealQuery = ApplyMealFilters(chaletId, source, paymentStatus, mealType, startDate, endDate);
            var addOnQuery = ApplyAddOnFilters(chaletId, source, paymentStatus, mealType, startDate, endDate);
            var combinedItems = CombineAndSortItems(mealQuery, addOnQuery, "Date", "desc", paymentStatus, mealType, source);

            decimal totalExpense = combinedItems.Sum(item => (decimal)item.TotalExpense);
            decimal totalPaid = combinedItems.Where(item => (bool)item.IsPaid).Sum(item => (decimal)item.TotalExpense);
            decimal totalUnpaid = combinedItems.Where(item => !(bool)item.IsPaid).Sum(item => (decimal)item.TotalExpense);

            var filterParts = new List<string>();
            if (chaletId.HasValue)
            {
                var chalet = _unitOfWork.Chalet.Get(c => c.Id == chaletId.Value);
                if (chalet != null) filterParts.Add($"Chalet: {(_isArabic ? chalet.NameAr : chalet.Name)}");
            }
            if (source != "All") filterParts.Add($"Source: {source}");
            if (paymentStatus != "All") filterParts.Add($"Status: {paymentStatus}");
            if (mealType != "All") filterParts.Add($"Type: {mealType}");

            return new MealExpenseReportData
            {
                Metadata = new ReportMetadata
                {
                    Title = _isArabic ? "تقرير مصاريف الوجبات" : "Meal Expense Report",
                    PeriodStart = startDate ?? DateTime.Now.AddMonths(-1).ToString("yyyy-MM-dd"),
                    PeriodEnd = endDate ?? DateTime.Now.ToString("yyyy-MM-dd"),
                    FilterDescription = filterParts.Any() ? string.Join(", ", filterParts) : "",
                    GeneratedAt = DateTime.Now.ToString("dd MMM yyyy HH:mm"),
                    IsRtl = _isArabic
                },
                TotalExpense = totalExpense,
                TotalPaid = totalPaid,
                TotalUnpaid = totalUnpaid,
                Items = combinedItems.Select(item => new MealExpenseReportRow
                {
                    Date = ((DateTime)item.Date).ToString("dd MMM yyyy"),
                    ChaletName = (string)item.ChaletName,
                    GuestName = (string)item.GuestName,
                    ItemName = (string)item.ItemName,
                    Source = (string)item.ItemSource,
                    Category = (string)item.ItemCategory,
                    Quantity = (int)item.Quantity,
                    UnitPrice = (decimal)item.ExpensePerUnit,
                    TotalExpense = (decimal)item.TotalExpense,
                    PaymentStatus = (bool)item.IsPaid ? "Paid" : "Unpaid"
                }).ToList()
            };
        }

        #endregion
    }
}