using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Core.Entities
{
    public class SocialMedia
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Platform { get; set; }

        [Required]
        [Url]
        public string Url { get; set; }

        [Required]
        [DisplayName("Icon Class")]
        public string IconClass { get; set; }
    }

}
