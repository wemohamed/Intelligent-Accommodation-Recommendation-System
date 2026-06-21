// Updated BookingVM.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ChaletBooking.Web.ViewModels
{
    public class BookingVM
    {
        public Booking? Booking { get; set; }
        [ValidateNever]
        public Chalet? Chalet { get; set; }

        // OLD SYSTEM - Kept for backward compatibility
        [ValidateNever]
        public List<DinnerOption>? DinnerOptions { get; set; }

        // NEW SYSTEM - Enhanced meal selection
        public MealSelectionViewModel? MealSelection { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem>? ChaletList { get; set; }
        public string? PreselectedChaletName { get; set; }
        public PartyCoordinator? PartyCoordinator { get; set; }
        public bool IsAdminBooking { get; set; } = false;

        [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100.")]
        [Display(Name = "Discount (%)")]
        public decimal? Discount { get; set; }
        public string? CouponCode { get; set; }
        [ValidateNever]
        public Coupon? AppliedCoupon { get; set; }
        // New: For price overriding
        public bool IncludeSecurityDeposit { get; set; } = true;
        public bool OverridePricing { get; set; } = false;
        public bool IsPartialPayment { get; set; } = false;
        [ModelBinder(BinderType = typeof(InvariantDecimalModelBinder))]
        public decimal? OverriddenTotalPrice { get; set; }

        // Helper properties for the new system
        public bool HasMealSelection => MealSelection?.DailySelections?.Any() == true;
        public int TotalSelectedMeals => MealSelection?.DailySelections?.Count(d => d.SelectedBreakfastId.HasValue || d.SelectedDinnerId.HasValue) ?? 0;
    }
}