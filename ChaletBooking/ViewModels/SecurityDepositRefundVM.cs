using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Utilities;
namespace ChaletBooking.Web.ViewModels
{
    public class SecurityDepositRefundVM
    {
        public List<Booking> PendingRefunds { get; set; } = new List<Booking>();
    }

    public class SecurityDepositRefundHistoryVM
    {
        public List<BookingSecurityDeposit> RefundedDeposits { get; set; } = new List<BookingSecurityDeposit>();
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? SearchTerm { get; set; }
        public RefundStatus? Status { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
    }
}