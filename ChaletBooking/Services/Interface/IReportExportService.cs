using ChaletBooking.Web.ViewModels;

namespace ChaletBooking.Web.Services.Interface
{
    public interface IReportExportService
    {
        byte[] GenerateFinancialPdf(FinancialReportData data);
        byte[] GenerateFinancialExcel(FinancialReportData data);
        byte[] GenerateBookingsPdf(BookingReportData data);
        byte[] GenerateBookingsExcel(BookingReportData data);
        byte[] GenerateMealExpensePdf(MealExpenseReportData data);
        byte[] GenerateMealExpenseExcel(MealExpenseReportData data);
        byte[] GenerateExpensePdf(ExpenseReportData data);
        byte[] GenerateExpenseExcel(ExpenseReportData data);
    }
}
