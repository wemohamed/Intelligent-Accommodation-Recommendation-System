using System;
using System.ComponentModel.DataAnnotations;

namespace ChaletBooking.Core.Entities
{
    public class WhatsAppTemplate
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Template Key")]
        public string TemplateKey { get; set; }

        [Required]
        [Display(Name = "Display Name")]
        public string DisplayName { get; set; }

        [Required]
        [Display(Name = "Arabic Body")]
        public string BodyAr { get; set; }

        [Required]
        [Display(Name = "English Body")]
        public string BodyEn { get; set; }

        [Display(Name = "Available Placeholders")]
        public string AvailablePlaceholders { get; set; }

        public DateTime LastModified { get; set; } = DateTime.UtcNow;
    }
}
