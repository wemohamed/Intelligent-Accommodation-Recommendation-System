// Enhanced MealSelectionViewModel.cs
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace ChaletBooking.Web.ViewModels
{
    public class MealSelectionViewModel
    {
        public int BookingId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int ChaletId { get; set; }
        public int NumberOfGuests { get; set; }
        public int ChaletCapacity { get; set; }

        // Selected meals for each day
        public List<DailyMealSelectionViewModel> DailySelections { get; set; } = new();

        // Available options
        public List<MealTypeViewModel> AvailableBreakfasts { get; set; } = new();
        public List<MealTypeViewModel> AvailableDinners { get; set; } = new();
        public List<AddOnViewModel> AvailableAddOns { get; set; } = new();

        // Backward compatibility
        public bool UseNewMealSystem { get; set; } = true;

        public int StayDuration => (CheckOutDate.Date - CheckInDate.Date).Days;

        public void InitializeDailySelections()
        {
            DailySelections.Clear();
            for (var date = CheckInDate.Date; date < CheckOutDate.Date; date = date.AddDays(1))
            {
                DailySelections.Add(new DailyMealSelectionViewModel
                {
                    Date = date,
                    SelectedAddOns = new List<SelectedAddOnViewModel>()
                });
            }
        }
    }

    public class DailyMealSelectionViewModel
    {
        public DateTime Date { get; set; }
        public int? SelectedBreakfastId { get; set; }
        public int? SelectedDinnerId { get; set; }
        public List<SelectedAddOnViewModel> SelectedAddOns { get; set; } = new();

        // For display purposes
        public string DayOfWeek => Date.ToString("dddd");
        public string FormattedDate => Date.ToString("MMM dd, yyyy");
        public string ShortDate => Date.ToString("MM/dd");

        // Selection helpers
        public bool HasSelections => SelectedBreakfastId.HasValue || SelectedDinnerId.HasValue || SelectedAddOns.Any();
        public string DateKey => Date.ToString("yyyy-MM-dd");

        public string? BreakfastTypeName { get; set; }
        public string? BreakfastTypeNameAr { get; set; }
        public string? DinnerTypeName { get; set; }
        public string? DinnerTypeNameAr { get; set; }

    }

    public class MealTypeViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DescriptionAr { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public string MealCategory { get; set; } = string.Empty; // "breakfast" or "dinner"
        public string? DinnerType { get; set; } // "cooked" or "uncooked" (null for breakfast)
        public string Source { get; set; } = string.Empty; // "restaurant" or "chalet"
        public int? ServingSize { get; set; } // Informational only — how many people this meal serves
        public decimal ExpensePerUnit { get; set; }
        public bool IsActive { get; set; } = true;

        // Calculated properties
        public decimal TotalPrice => Price;
        public string DisplayName => ServingSize.HasValue ? $"{Name} ({ServingSize} persons)" : Name;
        public string SourceIcon => Source == "restaurant" ? "🍽️" : "🏡";
        public string SourceLabel => Source == "restaurant" ? "Restaurant" : "Chalet";
        public string CategoryDisplay => MealCategory == "breakfast" ? "Breakfast" : "Dinner";
        public string TypeDisplay => DinnerType == "cooked" ? "Cooked" : DinnerType == "uncooked" ? "Uncooked" : "";
    }

    public class AddOnViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public string Source { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
        public decimal ExpensePerUnit { get; set; }
        public bool IsActive { get; set; } = true;

        // Calculated properties
        public decimal TotalPrice => Price * Quantity;
        public string SourceIcon => Source == "restaurant" ? "🍽️" : "🏡";
        public string SourceLabel => Source == "restaurant" ? "Restaurant" : "Chalet";
    }

    public class SelectedAddOnViewModel
    {
        public int AddOnId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; } = 1;
        public string Source { get; set; } = string.Empty;
        public decimal TotalPrice => Price * Quantity;
    }

    public class ChaletMealConfigVM
    {
        [ValidateNever]
        public ChaletMealConfig ChaletMealConfig { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> ChaletList { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> MealTypeList { get; set; }
    }

    #region Meal Expense/Payment Tracking ViewModels

    public class MealExpenseTrackingVM
    {
        // Filters
        public int? ChaletId { get; set; }
        public string Source { get; set; } // "All", "chalet", "restaurant"
        public string PaymentStatus { get; set; } // "All", "Unpaid", "Paid"
        public string MealType { get; set; } // "All", "Breakfast", "Dinner", "AddOn"
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Dropdown lists for filters
        public IEnumerable<SelectListItem> ChaletList { get; set; }
        public IEnumerable<SelectListItem> SourceList { get; set; } // "All", "Chalet", "Restaurant"
        public IEnumerable<SelectListItem> PaymentStatuses { get; set; } // "All", "Unpaid", "Paid"
        public IEnumerable<SelectListItem> MealTypeList { get; set; }

        // Summary Data (can be populated via API call)
        public decimal TotalExpenseAmount { get; set; }
        public decimal TotalPaidAmount { get; set; }
        public decimal TotalUnpaidAmount { get; set; }

        public MealExpenseTrackingVM()
        {
            // Default date range could be set here if desired
            StartDate = DateTime.Now.AddMonths(-1); // Example: Last month
            EndDate = DateTime.Now;
            PaymentStatus = "Unpaid"; // Default to showing unpaid items
            Source = "All"; // Or "restaurant" if focusing on that first
        }
    }

    public class ProcessMealPaymentVM
    {
        // IDs of selected BookingMealSelection and BookingAddOnSelection items
        // Comma-separated string for easy transport
        public string? SelectedMealSelectionIds { get; set; } = string.Empty; // e.g., "1,5,12"
        public string? SelectedAddOnSelectionIds { get; set; } = string.Empty; // e.g., "3,7,9"

        // Loaded items for display
        public List<BookingMealSelection> MealSelections { get; set; }
        public List<BookingAddOnSelection> AddOnSelections { get; set; }

        // Payment Details
        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Payment amount must be greater than zero.")]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(20)]
        public string PaymentMethod { get; set; } // Cash, Bank Transfer, Check, etc.

        [StringLength(500)]
        public string? PaymentNotes { get; set; }

        public IFormFile ReceiptImage { get; set; }
        [ValidateNever]
        public string ReceiptImagePath { get; set; }

        // Calculated Summary for confirmation
        public int TotalMealItems { get; set; }
        public int TotalAddOnItems { get; set; }
        public int TotalItems => TotalMealItems + TotalAddOnItems;
        public decimal TotalMealExpense { get; set; }
        public decimal TotalAddOnExpense { get; set; }
        public List<(int MealSelectionId, string MealType)> SelectedMealTypeInfo { get; set; } = new();

        // TotalAmount should match TotalMealExpense + TotalAddOnExpense

        public ProcessMealPaymentVM()
        {
            MealSelections = new List<BookingMealSelection>();
            AddOnSelections = new List<BookingAddOnSelection>();
            PaymentDate = DateTime.Now;
            PaymentMethod = "Cash"; // Default
        }
    }

    public class MealPaymentHistoryVM
    {
        // Filters
        public int? ChaletId { get; set; }
        public string Source { get; set; } // "All", "chalet", "restaurant"
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Dropdown lists for filters
        public IEnumerable<SelectListItem> ChaletList { get; set; }
        public IEnumerable<SelectListItem> SourceList { get; set; } // "All", "Chalet", "Restaurant"

        public MealPaymentHistoryVM()
        {
            // Default date range
            StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1); // Start of current month
            EndDate = DateTime.Now;
            Source = "All";
        }
    }
    #endregion
}