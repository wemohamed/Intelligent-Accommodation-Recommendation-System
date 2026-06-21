using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;

namespace ChaletBooking.Web.ViewModels
{
    public class ValidateCouponModel
    {
        public string Code { get; set; }
        public decimal ChaletPrice { get; set; }
        public decimal DinnerPrice { get; set; }
        public DateTime? BookingDate { get; set; }
    }
}
