using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Core.Entities
{
    public class ContactInfo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        [Display(Name = "Chef's Phone")]
        public string ChefPhone { get; set; }
    }

}
