using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace ChaletBooking.Web.ViewModels
{
    public class FinancialReportsVM
    {
        [ValidateNever]
        public IEnumerable<SelectListItem> ChaletList { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> ExpenseCategoryList { get; set; }

        // Filter properties
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? ChaletId { get; set; }
        public int? CategoryId { get; set; }
    }

    // Summary statistics DTO
    public class FinancialStatsDTO
    {
        // Revenue Summary
        public decimal TotalRevenue { get; set; }
        public int TotalBookings { get; set; }
        public decimal AverageBookingValue { get; set; }

        // Expense Summary
        public decimal TotalExpenses { get; set; }
        public int TotalExpenseItems { get; set; }
        public decimal AverageExpense { get; set; }
        public decimal GeneralExpenses { get; set; }
        public int GeneralExpenseItems { get; set; }

        // Profit Summary
        public decimal NetProfit { get; set; }
        public decimal ProfitMargin { get; set; }

        // Breakdown Data
        public List<RevenueByChaletDTO> RevenueByChalet { get; set; }
        public List<ExpenseByCategoryDTO> ExpensesByCategory { get; set; }
        public List<ExpenseByChaletDTO> ExpensesByChalet { get; set; }
        public List<MonthlyTrendDTO> MonthlyData { get; set; }

        // Period Info
        public string PeriodStart { get; set; }
        public string PeriodEnd { get; set; }
    }

    public class RevenueByChaletDTO
    {
        public string ChaletName { get; set; }
        public decimal Revenue { get; set; }
        public int BookingCount { get; set; }
    }

    public class ExpenseByCategoryDTO
    {
        public string CategoryName { get; set; }
        public decimal Amount { get; set; }
        public int ItemCount { get; set; }
    }

    public class ExpenseByChaletDTO
    {
        public string ChaletName { get; set; }
        public decimal Amount { get; set; }
        public int ItemCount { get; set; }
    }

    public class MonthlyTrendDTO
    {
        public string Month { get; set; }
        public decimal Revenue { get; set; }
        public decimal Expenses { get; set; }
        public decimal Profit { get; set; }
    }

    public class RevenueDetailDTO
    {
        public int Id { get; set; }
        public string ChaletName { get; set; }
        public string GuestName { get; set; }
        public string CheckInDate { get; set; }
        public string CheckOutDate { get; set; }
        public int Nights { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal SecurityDeposit { get; set; }
        public decimal NetRevenue { get; set; }
        public string Status { get; set; }
        public bool IsManual { get; set; }
        public string BookingSource { get; set; }
    }

    public class ExpenseDetailDTO
    {
        public int Id { get; set; }
        public string Date { get; set; }
        public decimal Amount { get; set; }
        public string CategoryName { get; set; }
        public string ChaletName { get; set; }
        public string Description { get; set; }
        public string PaymentMethod { get; set; }
        public string AddedBy { get; set; }
        public bool HasReceipt { get; set; }
    }
}