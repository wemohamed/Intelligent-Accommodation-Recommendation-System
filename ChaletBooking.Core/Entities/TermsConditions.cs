using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Core.Entities
{
    public class TermsConditions
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Content { get; set; }
        [Required]
        public string ContentAr { get; set; }

        [Required]
        public string Privacy { get; set; }
        [Required]
        public string PrivacyAr { get; set; }
    }
}
