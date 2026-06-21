using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChaletBooking.Core.Entities
{
    // To replace Legacy DinnerOption entity with enhanced features
    public class MealType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string NameAr { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string DescriptionAr { get; set; }


        public int? ServingSize { get; set; } // Informational only — how many people this meal serves

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        [Required]
        [MaxLength(20)]
        public string MealCategory { get; set; } // "breakfast", "dinner"

        [MaxLength(20)]
        public string? DinnerType { get; set; } // "cooked", "uncooked" (null for breakfast)

        [Required]
        [MaxLength(20)]
        public string Source { get; set; } // "restaurant", "chalet"

        [Column(TypeName = "decimal(18, 2)")]
        public decimal ExpensePerUnit { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }
}