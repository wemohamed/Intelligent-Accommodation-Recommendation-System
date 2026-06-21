using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChaletBooking.Core.Entities
{
    public class ChaletMealConfig
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ChaletId { get; set; }

        [Required]
        public int MealTypeId { get; set; }
        
        // shifted to MealType for better control
        // [Required]
        // public int ServingSize { get; set; } // 2 or 4

        public bool IsActive { get; set; } = true;

        [ForeignKey("ChaletId")]
        [ValidateNever]
        public Chalet Chalet { get; set; }

        [ForeignKey("MealTypeId")]
        [ValidateNever]
        public MealType MealType { get; set; }
    }
}