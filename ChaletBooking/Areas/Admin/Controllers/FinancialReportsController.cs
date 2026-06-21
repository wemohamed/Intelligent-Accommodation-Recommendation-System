using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Web.ViewModels;
using ChaletBooking.Web.Services.Interface;
using System.Globalization;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator)]
    public class FinancialReportsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<FinancialReportsController> _logger;
        private readonly IReportExportService _reportService;
        private bool isArabic => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";

        public FinancialReportsController(IUnitOfWork unitOfWork, ILogger<FinancialReportsController> logger, IReportExportService reportService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _reportService = reportService;
        }

        /// <summary>
        /// GET: /Admin/FinancialReports/Index
        /// Main financial reports dashboard
        /// </summary>
        public IActionResult Index()
        {
            var viewModel = new FinancialReportsVM
            {
                ChaletList = _unitOfWork.Chalet.GetAll().Select(c => new SelectListItem
                {
                    Text = isArabic ? c.NameAr : c.Name,
                    Value = c.Id.ToString()
                }),
                ExpenseCategoryList = _unitOfWork.ExpenseCategory.GetAll().Select(ec => new SelectListItem
                {
                    Text = isArabic ? ec.NameAr : ec.Name,
                    Value = ec.Id.ToString()
                })
            };

            return View(viewModel);
        }

        /// <summary>
        /// GET: /Admin/FinancialReports/GetFinancialStats
        /// Returns comprehensive financial statistics based on filters
        /// </summary>
        [HttpGet]
        public IActionResult GetFinancialStats(
            DateTime? startDate = null,
            DateTime? endDate = null,
            int? chaletId = null)
        {
            try
            {
                // Set default date range if not provided (current month)
                if (!startDate.HasValue)
                {
                    startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                }
                if (!endDate.HasValue)
                {
                    endDate = DateTime.Now.Date;
                }

                // Revenue Query - Only Confirmed and Completed bookings
                IQueryable<Booking> revenueQuery = _unitOfWork.Booking
                    .GetQueryable(includeProperties: "Chalet")
                    .Where(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed)
                    .Where(b => b.CheckInDate >= startDate.Value && b.CheckInDate <= endDate.Value);

                if (chaletId.HasValue)
                {
                    revenueQuery = revenueQuery.Where(b => b.ChaletId == chaletId.Value);
                }

                // Expense Query
                IQueryable<Expense> expenseQuery = _unitOfWork.Expense
                    .GetQueryable(includeProperties: "Category,Chalet")
                    .Where(e => e.Date >= startDate.Value && e.Date <= endDate.Value);

                if (chaletId.HasValue)
                {
                    expenseQuery = expenseQuery.Where(e => e.ChaletId == chaletId.Value);
                }

                // Calculate Revenue Statistics
                var bookings = revenueQuery.ToList();
                decimal totalRevenue = bookings.Sum(b => b.TotalPrice - b.SecurityDepositAmount);
                int totalBookings = bookings.Count;
                decimal averageBookingValue = totalBookings > 0 ? totalRevenue / totalBookings : 0;

                // Calculate Expense Statistics
                var expenses = expenseQuery.ToList();
                decimal totalExpenses = expenses.Sum(e => e.Amount);
                int totalExpenseItems = expenses.Count;
                decimal averageExpense = totalExpenseItems > 0 ? totalExpenses / totalExpenseItems : 0;

                // Net Profit
                decimal netProfit = totalRevenue - totalExpenses;
                decimal profitMargin = totalRevenue > 0 ? (netProfit / totalRevenue) * 100 : 0;

                // Revenue by Chalet
                var revenueByChalet = bookings
                    .GroupBy(b => new { b.ChaletId, ChaletName = isArabic ? b.Chalet.NameAr : b.Chalet.Name })
                    .Select(g => new RevenueByChaletDTO
                    {
                        ChaletName = g.Key.ChaletName,
                        Revenue = g.Sum(b => b.TotalPrice - b.SecurityDepositAmount),
                        BookingCount = g.Count()
                    })
                    .OrderByDescending(x => x.Revenue)
                    .ToList();

                // Expenses by Category
                var expensesByCategory = expenses
                    .GroupBy(e => new { e.CategoryId, CategoryName = isArabic ? e.Category.NameAr : e.Category.Name })
                    .Select(g => new ExpenseByCategoryDTO
                    {
                        CategoryName = g.Key.CategoryName,
                        Amount = g.Sum(e => e.Amount),
                        ItemCount = g.Count()
                    })
                    .OrderByDescending(x => x.Amount)
                    .ToList();

                // Expenses by Chalet
                var expensesByChalet = expenses
                    .Where(e => e.ChaletId.HasValue)
                    .GroupBy(e => new { e.ChaletId, ChaletName = isArabic ? e.Chalet.NameAr : e.Chalet.Name })
                    .Select(g => new ExpenseByChaletDTO
                    {
                        ChaletName = g.Key.ChaletName,
                        Amount = g.Sum(e => e.Amount),
                        ItemCount = g.Count()
                    })
                    .OrderByDescending(x => x.Amount)
                    .ToList();

                // General Expenses (not linked to chalets)
                decimal generalExpenses = expenses.Where(e => !e.ChaletId.HasValue).Sum(e => e.Amount);
                int generalExpenseItems = expenses.Count(e => !e.ChaletId.HasValue);

                // Monthly trend data (last 6 months from endDate)
                var monthlyData = new List<MonthlyTrendDTO>();
                for (int i = 5; i >= 0; i--)
                {
                    var monthStart = endDate.Value.AddMonths(-i);
                    monthStart = new DateTime(monthStart.Year, monthStart.Month, 1);
                    var monthEnd = monthStart.AddMonths(1).AddDays(-1);

                    var monthRevenue = bookings
                        .Where(b => b.CheckInDate >= monthStart && b.CheckInDate <= monthEnd)
                        .Sum(b => b.TotalPrice - b.SecurityDepositAmount);

                    var monthExpenses = expenses
                        .Where(e => e.Date >= monthStart && e.Date <= monthEnd)
                        .Sum(e => e.Amount);

                    monthlyData.Add(new MonthlyTrendDTO
                    {
                        Month = monthStart.ToString("MMM yyyy"),
                        Revenue = monthRevenue,
                        Expenses = monthExpenses,
                        Profit = monthRevenue - monthExpenses
                    });
                }

                return Json(new
                {
                    success = true,
                    // Summary
                    totalRevenue,
                    totalExpenses,
                    netProfit,
                    profitMargin,

                    // Revenue Details
                    totalBookings,
                    averageBookingValue,
                    revenueByChalet,

                    // Expense Details
                    totalExpenseItems,
                    averageExpense,
                    generalExpenses,
                    generalExpenseItems,
                    expensesByCategory,
                    expensesByChalet,

                    // Trends
                    monthlyData,

                    // Period Info
                    periodStart = startDate.Value.ToString("dd MMM yyyy"),
                    periodEnd = endDate.Value.ToString("dd MMM yyyy")
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetFinancialStats");
                return Json(new
                {
                    success = false,
                    error = "An error occurred while retrieving financial statistics."
                });
            }
        }

        /// <summary>
        /// GET: /Admin/FinancialReports/GetRevenueBreakdown
        /// Detailed revenue breakdown
        /// </summary>
        [HttpGet]
        public IActionResult GetRevenueBreakdown(
            DateTime? startDate = null,
            DateTime? endDate = null,
            int? chaletId = null)
        {
            try
            {
                if (!startDate.HasValue) startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                if (!endDate.HasValue) endDate = DateTime.Now.Date;

                IQueryable<Booking> query = _unitOfWork.Booking
                    .GetQueryable(includeProperties: "Chalet")
                    .Where(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed)
                    .Where(b => b.CheckInDate >= startDate.Value && b.CheckInDate <= endDate.Value);

                if (chaletId.HasValue)
                {
                    query = query.Where(b => b.ChaletId == chaletId.Value);
                }

                var bookings = query.OrderByDescending(b => b.CheckInDate).ToList();

                var revenueData = bookings.Select(b => new RevenueDetailDTO
                {
                    Id = b.Id,
                    ChaletName = isArabic ? b.Chalet.NameAr : b.Chalet.Name,
                    GuestName = b.GuestName,
                    CheckInDate = b.CheckInDate.ToString("dd MMM yyyy"),
                    CheckOutDate = b.CheckOutDate.ToString("dd MMM yyyy"),
                    Nights = (b.CheckOutDate - b.CheckInDate).Days,
                    TotalPrice = b.TotalPrice,
                    SecurityDeposit = b.SecurityDepositAmount,
                    NetRevenue = b.TotalPrice - b.SecurityDepositAmount,
                    Status = b.Status.ToString(),
                    IsManual = b.IsManual ?? false,
                    BookingSource = b.BookingSource?.ToString() ?? (b.IsManual == true ? "Manual" : "Online")
                }).ToList();

                return Json(new
                {
                    success = true,
                    data = revenueData,
                    totalRecords = revenueData.Count,
                    totalRevenue = revenueData.Sum(r => r.NetRevenue)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetRevenueBreakdown");
                return Json(new { success = false, error = "An error occurred." });
            }
        }

        /// <summary>
        /// GET: /Admin/FinancialReports/GetExpenseBreakdown
        /// Detailed expense breakdown
        /// </summary>
        [HttpGet]
        public IActionResult GetExpenseBreakdown(
            DateTime? startDate = null,
            DateTime? endDate = null,
            int? chaletId = null,
            int? categoryId = null)
        {
            try
            {
                if (!startDate.HasValue) startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                if (!endDate.HasValue) endDate = DateTime.Now.Date;

                IQueryable<Expense> query = _unitOfWork.Expense
                    .GetQueryable(includeProperties: "Category,Chalet")
                    .Where(e => e.Date >= startDate.Value && e.Date <= endDate.Value);

                if (chaletId.HasValue)
                {
                    query = query.Where(e => e.ChaletId == chaletId.Value);
                }

                if (categoryId.HasValue)
                {
                    query = query.Where(e => e.CategoryId == categoryId.Value);
                }

                var expenses = query.OrderByDescending(e => e.Date).ToList();

                var expenseData = expenses.Select(e => new ExpenseDetailDTO
                {
                    Id = e.Id,
                    Date = e.Date.ToString("dd MMM yyyy"),
                    Amount = e.Amount,
                    CategoryName = isArabic ? e.Category.NameAr : e.Category.Name,
                    ChaletName = e.Chalet != null
                        ? (isArabic ? e.Chalet.NameAr : e.Chalet.Name)
                        : (isArabic ? "نفقة عامة" : "General"),
                    Description = e.Description ?? string.Empty,
                    PaymentMethod = e.PaymentMethod,
                    AddedBy = e.AddedBy,
                    HasReceipt = !string.IsNullOrEmpty(e.ReceiptUrl)
                }).ToList();

                return Json(new
                {
                    success = true,
                    data = expenseData,
                    totalRecords = expenseData.Count,
                    totalExpenses = expenseData.Sum(e => e.Amount)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetExpenseBreakdown");
                return Json(new { success = false, error = "An error occurred." });
            }
        }

        // ── Export Actions ──────────────────────────────────────────

        [HttpGet]
        public IActionResult ExportExcel(DateTime? startDate = null, DateTime? endDate = null, int? chaletId = null)
        {
            var data = BuildFinancialReportData(startDate, endDate, chaletId);
            var bytes = _reportService.GenerateFinancialExcel(data);
            var fileName = $"FinancialReport_{data.Metadata.PeriodStart}_{data.Metadata.PeriodEnd}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet]
        public IActionResult ExportPdf(DateTime? startDate = null, DateTime? endDate = null, int? chaletId = null)
        {
            var data = BuildFinancialReportData(startDate, endDate, chaletId);
            var bytes = _reportService.GenerateFinancialPdf(data);
            var fileName = $"FinancialReport_{data.Metadata.PeriodStart}_{data.Metadata.PeriodEnd}.pdf";
            return File(bytes, "application/pdf", fileName);
        }

        // ── Shared Data Builder ─────────────────────────────────────

        private FinancialReportData BuildFinancialReportData(DateTime? startDate, DateTime? endDate, int? chaletId)
        {
            if (!startDate.HasValue) startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            if (!endDate.HasValue) endDate = DateTime.Now.Date;

            // Revenue
            IQueryable<Booking> revenueQuery = _unitOfWork.Booking
                .GetQueryable(includeProperties: "Chalet")
                .Where(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed)
                .Where(b => b.CheckInDate >= startDate.Value && b.CheckInDate <= endDate.Value);

            if (chaletId.HasValue) revenueQuery = revenueQuery.Where(b => b.ChaletId == chaletId.Value);

            var bookings = revenueQuery.OrderByDescending(b => b.CheckInDate).ToList();
            decimal totalRevenue = bookings.Sum(b => b.TotalPrice - b.SecurityDepositAmount);
            int totalBookings = bookings.Count;
            decimal averageBookingValue = totalBookings > 0 ? totalRevenue / totalBookings : 0;

            // Expenses
            IQueryable<Expense> expenseQuery = _unitOfWork.Expense
                .GetQueryable(includeProperties: "Category,Chalet")
                .Where(e => e.Date >= startDate.Value && e.Date <= endDate.Value);

            if (chaletId.HasValue) expenseQuery = expenseQuery.Where(e => e.ChaletId == chaletId.Value);

            var expenses = expenseQuery.OrderByDescending(e => e.Date).ToList();
            decimal totalExpenses = expenses.Sum(e => e.Amount);
            decimal netProfit = totalRevenue - totalExpenses;
            decimal profitMargin = totalRevenue > 0 ? (netProfit / totalRevenue) * 100 : 0;

            // Filter description
            var filterParts = new List<string>();
            if (chaletId.HasValue)
            {
                var chalet = _unitOfWork.Chalet.Get(c => c.Id == chaletId.Value);
                if (chalet != null) filterParts.Add($"Chalet: {(isArabic ? chalet.NameAr : chalet.Name)}");
            }

            // Monthly trend
            var monthlyData = new List<MonthlyTrendDTO>();
            for (int i = 5; i >= 0; i--)
            {
                var monthStart = endDate.Value.AddMonths(-i);
                monthStart = new DateTime(monthStart.Year, monthStart.Month, 1);
                var monthEnd = monthStart.AddMonths(1).AddDays(-1);
                monthlyData.Add(new MonthlyTrendDTO
                {
                    Month = monthStart.ToString("MMM yyyy"),
                    Revenue = bookings.Where(b => b.CheckInDate >= monthStart && b.CheckInDate <= monthEnd).Sum(b => b.TotalPrice - b.SecurityDepositAmount),
                    Expenses = expenses.Where(e => e.Date >= monthStart && e.Date <= monthEnd).Sum(e => e.Amount),
                    Profit = bookings.Where(b => b.CheckInDate >= monthStart && b.CheckInDate <= monthEnd).Sum(b => b.TotalPrice - b.SecurityDepositAmount)
                          - expenses.Where(e => e.Date >= monthStart && e.Date <= monthEnd).Sum(e => e.Amount)
                });
            }

            return new FinancialReportData
            {
                Metadata = new ReportMetadata
                {
                    Title = isArabic ? "التقرير المالي" : "Financial Report",
                    PeriodStart = startDate.Value.ToString("yyyy-MM-dd"),
                    PeriodEnd = endDate.Value.ToString("yyyy-MM-dd"),
                    FilterDescription = filterParts.Any() ? string.Join(", ", filterParts) : "",
                    GeneratedAt = DateTime.Now.ToString("dd MMM yyyy HH:mm"),
                    IsRtl = isArabic
                },
                TotalRevenue = totalRevenue,
                TotalExpenses = totalExpenses,
                NetProfit = netProfit,
                ProfitMargin = profitMargin,
                TotalBookings = totalBookings,
                AverageBookingValue = averageBookingValue,
                RevenueByChalet = bookings
                    .GroupBy(b => new { b.ChaletId, ChaletName = isArabic ? b.Chalet.NameAr : b.Chalet.Name })
                    .Select(g => new RevenueByChaletDTO { ChaletName = g.Key.ChaletName, Revenue = g.Sum(b => b.TotalPrice - b.SecurityDepositAmount), BookingCount = g.Count() })
                    .OrderByDescending(x => x.Revenue).ToList(),
                ExpensesByCategory = expenses
                    .GroupBy(e => new { e.CategoryId, CategoryName = isArabic ? e.Category.NameAr : e.Category.Name })
                    .Select(g => new ExpenseByCategoryDTO { CategoryName = g.Key.CategoryName, Amount = g.Sum(e => e.Amount), ItemCount = g.Count() })
                    .OrderByDescending(x => x.Amount).ToList(),
                RevenueDetails = bookings.Select(b => new RevenueDetailDTO
                {
                    Id = b.Id, ChaletName = isArabic ? b.Chalet.NameAr : b.Chalet.Name, GuestName = b.GuestName,
                    CheckInDate = b.CheckInDate.ToString("dd MMM yyyy"), CheckOutDate = b.CheckOutDate.ToString("dd MMM yyyy"),
                    Nights = (b.CheckOutDate - b.CheckInDate).Days, TotalPrice = b.TotalPrice, SecurityDeposit = b.SecurityDepositAmount,
                    NetRevenue = b.TotalPrice - b.SecurityDepositAmount, Status = b.Status.ToString(),
                    IsManual = b.IsManual ?? false, BookingSource = b.BookingSource?.ToString() ?? (b.IsManual == true ? "Manual" : "Online")
                }).ToList(),
                ExpenseDetails = expenses.Select(e => new ExpenseDetailDTO
                {
                    Id = e.Id, Date = e.Date.ToString("dd MMM yyyy"), Amount = e.Amount,
                    CategoryName = isArabic ? e.Category.NameAr : e.Category.Name,
                    ChaletName = e.Chalet != null ? (isArabic ? e.Chalet.NameAr : e.Chalet.Name) : (isArabic ? "نفقة عامة" : "General"),
                    Description = e.Description ?? "", PaymentMethod = e.PaymentMethod, AddedBy = e.AddedBy,
                    HasReceipt = !string.IsNullOrEmpty(e.ReceiptUrl)
                }).ToList(),
                MonthlyData = monthlyData
            };
        }
    }
}