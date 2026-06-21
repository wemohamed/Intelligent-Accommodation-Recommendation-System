using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;

namespace ChaletBooking.Web.ViewModels
{
    public class PriceAdjustmentVM
    {
        public PriceAdjustment PriceAdjustment { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> ChaletList { get; set; }
    }
}
