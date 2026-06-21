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
    public class Expense
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public DateTime Date { get; set; } = DateTime.UtcNow;
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        [ValidateNever]
        public ExpenseCategory Category { get; set; }
        public string? Description { get; set; }
        public int? ChaletId { get; set; }
        [ForeignKey("ChaletId")]
        [ValidateNever]
        public Chalet? Chalet { get; set; }

        // New fields
        [ValidateNever]
        public string AddedBy { get; set; }
        [Required]
        public string PaymentMethod { get; set; } = "Cash"; // Default to Cash
        public string? ReceiptUrl { get; set; }
    }
}
