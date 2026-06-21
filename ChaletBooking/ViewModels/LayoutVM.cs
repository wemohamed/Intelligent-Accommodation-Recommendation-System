using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;

namespace ChaletBooking.Web.ViewModels
{
    public class LayoutVM
    {
        public ContactInfo contactInfo { get; set; }
        public IEnumerable<SocialMedia> socialMedia { get; set; }
        public IEnumerable<Chalet> chalets { get; set; }
        public bool IsChaletDirectoryEnabled { get; set; }
        public bool IsCalendarFilterEnabled { get; set; }
    }
}
