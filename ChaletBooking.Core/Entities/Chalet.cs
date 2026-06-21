using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ChaletBooking.Core.Entities
{
    public class Chalet
    {
        public int Id { get; set; }

        [MaxLength(50)]
        [Required]
        public string Name { get; set; }
        [MaxLength(50)]
        [Required]
        [DisplayName("Name in Arabic")]
        public string NameAr { get; set; }

        [MaxLength(200)]
        [DisplayName("Short Description")]
        public string? ShortDescription { get; set; }
        [MaxLength(200)]
        [DisplayName("Short Description in Arabic")]
        public string? ShortDescriptionAr { get; set; }

        [Required]
        [DisplayName("Detailed Description")]
        public string DetailedDescription { get; set; }
        [Required]
        [DisplayName("Detailed Description in Arabic")]
        public string DetailedDescriptionAr { get; set; }

        [DisplayName("Weekday Price per night")]
        [Range(1, 10000)]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal WeekdayPrice { get; set; }

        [DisplayName("Weekend Price per night")]
        [Range(1, 10000)]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal WeekendPrice { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal SecurityDepositAmount { get; set; } = 0;

        [DisplayName("Area in sqm")]
        public int Area { get; set; }

        [Required]
        public int NumberOfGuests { get; set; }
        [Required]
        public bool AllowsChildren { get; set; }

        [Required]
        public string Capacity { get; set; }
        [Required]
        [DisplayName("Capacity in Arabic")]
        public string CapacityAr { get; set; }

        // Media properties
        [DisplayName("Main Image")]
        public string? MainImageUrl { get; set; }
        [DisplayName("Additional Images")]
        public List<string>? AdditionalImageUrls { get; set; }
        [DisplayName("Video")]
        public string? VideoUrl { get; set; }

        [Required]
        [Phone]
        [DisplayName("Gate Sim Number")]
        public string GateSimNumber { get; set; }

        [Required]
        public TimeOnly CheckInTime { get; set; }
        [Required]
        public TimeOnly CheckOutTime { get; set; }

        // --- Booking Modes ---
        public bool SupportsFullDay { get; set; } = true;
        public bool SupportsEveningSlot { get; set; } = false;

        // Evening slot window (required when SupportsEveningSlot = true)
        public TimeOnly? EveningSlotStart { get; set; }
        public TimeOnly? EveningSlotEnd { get; set; }

        // Evening slot pricing
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? EveningSlotWeekdayPrice { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? EveningSlotWeekendPrice { get; set; }

        // Evening slot security deposit (null = use SecurityDepositAmount)
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? EveningSlotSecurityDeposit { get; set; }

        // Cleaning buffer between bookings (minutes)
        public int BufferMinutes { get; set; } = 60;

        // iCal: export evening bookings as full-day blocks (safe for OTAs)
        public bool IcalExportBlocksFullDay { get; set; } = true;

        [ValidateNever]
        [JsonIgnore]
        public ICollection<ChaletAmenity> ChaletAmenities { get; set; } = new List<ChaletAmenity>();
        [ValidateNever]
        [JsonIgnore]
        public ICollection<ChaletMainAmenity> ChaletMainAmenities { get; set; } = new List<ChaletMainAmenity>();
        [ValidateNever]
        [JsonIgnore]
        public ICollection<Booking> Bookings { get; set; }
        [ValidateNever]
        [JsonIgnore]
        public ICollection<PriceAdjustment> PriceAdjustments { get; set; } = new List<PriceAdjustment>();
        [ValidateNever]
        [JsonIgnore]
        public ICollection<ChaletReview> Reviews { get; set; } = new List<ChaletReview>();
    }
}
