using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using ChaletBooking.Core.Utilities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ChaletBooking.Core.Entities
{
    public class ChaletReview
    {
        public int Id { get; set; }

        [Required]
        public int ChaletId { get; set; }
        [ForeignKey("ChaletId")]
        [ValidateNever]
        [JsonIgnore]
        public Chalet Chalet { get; set; }

        public int? BookingId { get; set; }
        [ForeignKey("BookingId")]
        [ValidateNever]
        [JsonIgnore]
        public Booking? Booking { get; set; }

        public string? GuestUserId { get; set; }

        [Required, MaxLength(100)]
        public string GuestName { get; set; }

        [MaxLength(200)]
        public string? GuestEmail { get; set; }

        [Required, Range(1, 5)]
        public int Rating { get; set; }

        [Required, MaxLength(2000)]
        public string ReviewText { get; set; }

        public double? SentimentScore { get; set; }

        [MaxLength(20)]
        public string? SentimentLabel { get; set; }

        public ReviewStatus Status { get; set; } = ReviewStatus.Pending;

        [MaxLength(2000)]
        public string? AdminReply { get; set; }

        public DateTime? AdminReplyDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
