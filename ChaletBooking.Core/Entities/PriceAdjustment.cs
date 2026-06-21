using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;

namespace ChaletBooking.Core.Entities
{
    public class PriceAdjustment
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public DateTime? StartDate { get; set; }
        [Required]
        public DateTime? EndDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Required]
        public decimal AdjustmentAmount { get; set; }
        public string? Description { get; set; }

        [ForeignKey("Chalet")]
        public int ChaletId { get; set; }
        [ValidateNever]
        public Chalet Chalet { get; set; }
    }
}
