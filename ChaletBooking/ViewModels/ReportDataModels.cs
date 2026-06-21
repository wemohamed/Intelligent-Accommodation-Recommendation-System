namespace ChaletBooking.Web.ViewModels
{
    public class ReportMetadata
    {
        public string Title { get; set; } = string.Empty;
        public string PeriodStart { get; set; } = string.Empty;
        public string PeriodEnd { get; set; } = string.Empty;
        public string FilterDescription { get; set; } = string.Empty;
        public string GeneratedAt { get; set; } = string.Empty;
        public string Currency { get; set; } = "OMR";
        public bool IsRtl { get; set; }
    }

    public class FinancialReportData
    {
        public ReportMetadata Metadata { get; set; } = new();
        public decimal TotalRevenue { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetProfit { get; set; }
        public decimal ProfitMargin { get; set; }
        public int TotalBookings { get; set; }
        public decimal AverageBookingValue { get; set; }
        public List<RevenueByChaletDTO> RevenueByChalet { get; set; } = new();
        public List<ExpenseByCategoryDTO> ExpensesByCategory { get; set; } = new();
        public List<RevenueDetailDTO> RevenueDetails { get; set; } = new();
        public List<ExpenseDetailDTO> ExpenseDetails { get; set; } = new();
        public List<MonthlyTrendDTO> MonthlyData { get; set; } = new();
    }

    public class BookingReportData
    {
        public ReportMetadata Metadata { get; set; } = new();
        public List<BookingReportRow> Bookings { get; set; } = new();
        public decimal TotalRevenue { get; set; }
        public int TotalCount { get; set; }
    }

    public class BookingReportRow
    {
        public int Id { get; set; }
        public string ChaletName { get; set; } = string.Empty;
        public string GuestName { get; set; } = string.Empty;
        public string GuestPhone { get; set; } = string.Empty;
        public string CheckInDate { get; set; } = string.Empty;
        public string CheckOutDate { get; set; } = string.Empty;
        public int Nights { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public decimal SecurityDeposit { get; set; }
        public string Source { get; set; } = string.Empty;
        public string PaymentDate { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
    }

    public class MealExpenseReportData
    {
        public ReportMetadata Metadata { get; set; } = new();
        public List<MealExpenseReportRow> Items { get; set; } = new();
        public decimal TotalExpense { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalUnpaid { get; set; }
    }

    public class MealExpenseReportRow
    {
        public string Date { get; set; } = string.Empty;
        public string ChaletName { get; set; } = string.Empty;
        public string GuestName { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalExpense { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
    }

    public class ExpenseReportData
    {
        public ReportMetadata Metadata { get; set; } = new();
        public List<ExpenseReportRow> Items { get; set; } = new();
        public decimal TotalAmount { get; set; }
    }

    public class ExpenseReportRow
    {
        public string Date { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string ChaletName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public string AddedBy { get; set; } = string.Empty;
    }
}
