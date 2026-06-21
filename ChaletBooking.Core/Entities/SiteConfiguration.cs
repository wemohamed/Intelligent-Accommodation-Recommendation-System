using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChaletBooking.Core.Entities
{
    public class SiteConfiguration
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Site Name")]
        public string SiteName { get; set; }

        [Required]
        [Display(Name = "Site Name (Arabic)")]
        public string SiteNameAr { get; set; }

        [Display(Name = "Logo URL")]
        public string LogoUrl { get; set; }

        [Display(Name = "Icon URL")]
        public string IconUrl { get; set; }

        [Display(Name = "Hero Title")]
        public string HeroTitle { get; set; }

        [Display(Name = "Hero Title (Arabic)")]
        public string HeroTitleAr { get; set; }

        [Display(Name = "Hero Description")]
        public string HeroDescription { get; set; }

        [Display(Name = "Hero Description (Arabic)")]
        public string HeroDescriptionAr { get; set; }

        [Display(Name = "Primary Color")]
        public string PrimaryColor { get; set; }

        [Display(Name = "Secondary Color")]
        public string SecondaryColor { get; set; }

        [Display(Name = "Accent Color")]
        public string? AccentColor { get; set; }

        [Display(Name = "Contact Email")]
        [EmailAddress]
        public string ContactEmail { get; set; }

        [Display(Name = "Contact Phone")]
        [Phone]
        public string ContactPhone { get; set; }

        [Display(Name = "WhatsApp Number")]
        [Phone]
        public string WhatsAppNumber { get; set; }

        [Display(Name = "Footer Description")]
        public string FooterDescription { get; set; }

        [Display(Name = "Footer Description (Arabic)")]
        public string FooterDescriptionAr { get; set; }

        // --- Location & Maps ---
        [Display(Name = "Google Maps Short URL")]
        public string GoogleMapsUrl { get; set; }

        [Display(Name = "Google Maps Embed URL")]
        public string GoogleMapsEmbedUrl { get; set; }

        [Display(Name = "Location Name")]
        public string LocationName { get; set; }

        [Display(Name = "Location Name (Arabic)")]
        public string LocationNameAr { get; set; }

        // --- Hero Section Media ---
        [Display(Name = "Hero Video URL")]
        public string HeroVideoUrl { get; set; }

        [Display(Name = "Hero Fallback Image URL")]
        public string HeroFallbackImageUrl { get; set; }

        // --- About Section Images ---
        [Display(Name = "About Image 1 URL")]
        public string AboutImageUrl1 { get; set; }

        [Display(Name = "About Image 2 URL")]
        public string AboutImageUrl2 { get; set; }

        [Display(Name = "About Image 3 URL")]
        public string AboutImageUrl3 { get; set; }

        // --- Misc Branding ---
        [Display(Name = "Payment Logos Image URL")]
        public string PaymentLogosImageUrl { get; set; }

        [Display(Name = "Google Site Verification")]
        public string GoogleSiteVerification { get; set; }

        [Display(Name = "Formspree Endpoint")]
        public string FormspreeEndpoint { get; set; }

        // --- WhatsApp Message Config ---
        [Display(Name = "Website URL")]
        public string WebsiteUrl { get; set; }

        [Display(Name = "YouTube URL")]
        public string YoutubeUrl { get; set; }

        [Display(Name = "Wi-Fi Password")]
        public string WifiPassword { get; set; }

        [Display(Name = "Management Phone")]
        public string ManagementPhone { get; set; }

        [Display(Name = "Room Service Phone")]
        public string RoomServicePhone { get; set; }

        [Display(Name = "Late Checkout Fee (OMR)")]
        public decimal LateCheckoutFee { get; set; }

        [Display(Name = "Late Checkout Interval (minutes)")]
        public int LateCheckoutInterval { get; set; }

        // --- WhatsApp API Settings ---
        [Display(Name = "WhatsApp Device ID")]
        public string WhatsAppDeviceId { get; set; }

        [Display(Name = "WhatsApp Device Token")]
        public string WhatsAppDeviceToken { get; set; }

        [Display(Name = "WhatsApp Proxy URL")]
        public string WhatsAppProxyUrl { get; set; }

        // --- Feature Toggles ---
        public bool IsWhatsAppEnabled { get; set; } = true;
        public bool IsSmsEnabled { get; set; } = true;
        public bool IsIcalExportEnabled { get; set; } = true;
        public bool IsIcalImportEnabled { get; set; } = true;
        public bool IsChaletDirectoryEnabled { get; set; } = false;
        public bool IsCalendarFilterEnabled { get; set; } = false;
        public bool IsPaymentBypassEnabled { get; set; } = false; // Dev/testing override — bypasses all payment methods
        public bool IsBookingLookupEnabled { get; set; } = true; // Guest-facing "Find Your Booking" panel
        public bool IsReviewsEnabled { get; set; } = false;
        public bool IsSentimentAnalysisEnabled { get; set; } = false;

        // --- Payment Methods ---
        public bool IsOnlinePaymentEnabled { get; set; } = true;
        public bool IsCashOnArrivalEnabled { get; set; } = false;
        public bool IsManualTransferEnabled { get; set; } = false;

        // Manual Transfer: bilingual payment instructions shown to guest
        public string? ManualPaymentInstructions { get; set; }
        public string? ManualPaymentInstructionsAr { get; set; }

        // --- Initial/Partial Payment ---
        public bool IsInitialPaymentEnabled { get; set; } = false;
        // Maps to SD.InitialPaymentType: 0=Percentage, 1=FixedAmount
        public int InitialPaymentType { get; set; } = 0;
        [Column(TypeName = "decimal(10, 3)")]
        public decimal InitialPaymentValue { get; set; } = 50m; // 50% default
        public bool InitialPaymentIncludesSecurityDeposit { get; set; } = true;
    }
}
