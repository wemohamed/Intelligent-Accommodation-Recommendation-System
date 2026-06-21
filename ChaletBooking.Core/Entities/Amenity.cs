using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ChaletBooking.Core.Entities
{
    public class Amenity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [DisplayName("Name in Arabic")]
        public string NameAr { get; set; }

        public ICollection<ChaletAmenity> ChaletAmenities { get; set; } = new List<ChaletAmenity>();
    }
}
