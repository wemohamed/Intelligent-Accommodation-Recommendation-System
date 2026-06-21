using ChaletBooking.Core.Entities;

namespace ChaletBooking.Web.ViewModels
{
    public class DetailsViewVM
    {
        public Chalet Chalet { get; set; }
        public IEnumerable<Amenity> Amenities { get; set; }
        public IEnumerable<MainAmenity> MainAmenities { get; set; }
        public ContactInfo ContactInfo { get; set; }
    }
}
