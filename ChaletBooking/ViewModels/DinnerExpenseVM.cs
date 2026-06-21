using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ChaletBooking.Web.ViewModels
{
    public class DinnerExpenseVM
    {
        public IEnumerable<SelectListItem> ChaletList { get; set; }
        public IEnumerable<SelectListItem> DinnerOptionList { get; set; }
    }

    public class DinnerPaymentTrackingVM
    {
        public IEnumerable<SelectListItem> ChaletList { get; set; }
        public IEnumerable<SelectListItem> DinnerOptionList { get; set; }
        public IEnumerable<SelectListItem> DinnerPaymentStatuses { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class DinnerPaymentHistoryVM
    {
        public IEnumerable<SelectListItem> ChaletList { get; set; }
        public IEnumerable<SelectListItem> DinnerOptionList { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalPages { get; set; }
    }

    // ProcessDinnerPaymentVM.cs update
    public class ProcessDinnerPaymentVM
    {
        public string SelectedDinnerIds { get; set; }
        [ValidateNever]
        public IEnumerable<BookingDinnerOption> DinnerExpenses { get; set; }

        [Required]
        [Display(Name = "Payment Date")]
        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; }

        [Required]
        [Display(Name = "Payment Amount")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Payment amount must be greater than 0")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Payment Notes")]
        [StringLength(500)]
        public string? PaymentNotes { get; set; }

        [Display(Name = "Receipt Image")]
        [Required]
        public IFormFile ReceiptImage { get; set; }

        [Display(Name = "Payment Method")]
        [Required]
        public string PaymentMethod { get; set; }

        [ValidateNever]
        public List<SelectListItem> PaymentMethods { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Text = "Cash", Value = "Cash" },
            new SelectListItem { Text = "Card", Value = "Card" },
            new SelectListItem { Text = "Other", Value = "Other" }
        };
    }

    public class DinnerPaymentDetailsVM
    {
        public DinnerPayment Payment { get; set; }
        public IEnumerable<BookingDinnerOption> DinnerExpenses { get; set; }
        public int TotalDinnerCount { get; set; }
        public int TotalPlateCount { get; set; }
    }

    public class DinnerPaymentSummaryVM
    {
        public decimal TotalExpenseAmount { get; set; }
        public decimal ThisMonthExpenses { get; set; }
        public decimal TotalPaidAmount { get; set; }
        public decimal TotalUnpaidAmount { get; set; }
        public decimal PaidPercentage { get; set; }
        public int UniqueDinnerOptionsCount { get; set; }
        public int ChaletsWithDinnersCount { get; set; }
    }
}