using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;

namespace ChaletBooking.Web.ViewModels
{
    public class ExpenseVM
    {
        public Expense? Expense { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem>? CategoryList { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem>? ChaletList { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> PaymentMethodList { get; set; }
    }
}
