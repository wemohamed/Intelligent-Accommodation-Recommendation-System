using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChaletBooking.Core.Entities
{
    // Legacy entity for tracking dinner payments - To be deprecated
    public class DinnerPayment
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public DateTime PaymentDate { get; set; }
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PaymentAmount { get; set; }
        [StringLength(500)]
        public string? PaymentNotes { get; set; }
        [StringLength(255)]
        public string ReceiptImagePath { get; set; }
        [Required]
        public DateTime CreatedDate { get; set; }
        [Required]
        [StringLength(50)]
        public string AddedBy { get; set; }
        [Required]
        [StringLength(20)]
        public string PaymentMethod { get; set; }
    }
}