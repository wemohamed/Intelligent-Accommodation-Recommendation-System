using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Core.Entities
{
    // Legacy entity for dinner options - To be deprecated
    public class DinnerOption
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        [DisplayName("Name in Arabic")]
        public string NameAr { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        [DisplayName("Description in Arabic")]
        public string DescriptionAr { get; set; }

        [Required]
        [Range(0, 1000)]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; }
        [DisplayName("Image Url")]
        public string? ImageUrl { get; set; }
        [NotMapped]
        [Range(0,5)]
        public int PlateCount { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal ExpensePerPlate { get; set; }

    }
}
