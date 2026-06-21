using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ChaletBooking.Core.Entities
{
    public class ChaletAmenity
    {
        [Key]
        public int Id { get; set; }

        public int ChaletId { get; set; }
        [ForeignKey("ChaletId")]
        [ValidateNever]
        public Chalet Chalet { get; set; }

        public int AmenityId { get; set; }
        [ForeignKey("AmenityId")]
        [ValidateNever]
        public Amenity Amenity { get; set; }
    }
}
