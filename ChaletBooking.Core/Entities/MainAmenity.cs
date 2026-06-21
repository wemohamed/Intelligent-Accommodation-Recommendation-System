using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ChaletBooking.Core.Entities
{
    public class MainAmenity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [DisplayName("Name in Arabic")]
        public string NameAr { get; set; }
        [DisplayName("Icon Class")]
        public string? IconClass { get; set; }

        public ICollection<ChaletMainAmenity> ChaletMainAmenities { get; set; } = new List<ChaletMainAmenity>();
    }
}
