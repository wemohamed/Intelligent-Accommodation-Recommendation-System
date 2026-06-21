using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;
using System.Collections.Generic;

namespace ChaletBooking.Web.ViewModels
{
    public class CouponVM
    {
        public Coupon Coupon { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem>? CouponTypeList { get; set; }
    }
}