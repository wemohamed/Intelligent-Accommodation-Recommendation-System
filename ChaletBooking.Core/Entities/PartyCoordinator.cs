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
    public class PartyCoordinator
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string? Name { get; set; }
        [MaxLength(100)]
        public string? NameAr { get; set; }

        [Required]
        [MaxLength(400)]
        public string Title { get; set; }
        [Required]
        [MaxLength(400)]
        public string TitleAr { get; set; }

        [Phone]
        [Required]
        public string Phone { get; set; }
        [Phone]
        public string? Phone2 { get; set; }

        [Required]
        public string Description { get; set; }
        [Required]
        public string DescriptionAr { get; set; }

        [Required]
        [ValidateNever]
        public List<string> Services { get; set; }
        [Required]
        [ValidateNever]
        public List<string> ServicesAr { get; set; }

        [DisplayName("Sample Images")]
        [Required]
        [ValidateNever]
        public List<string>? ImageUrls { get; set; }
    }

}
