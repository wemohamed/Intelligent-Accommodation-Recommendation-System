using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ChaletBooking.Core.Entities
{
    public class ChaletReviewSummary
    {
        public int Id { get; set; }

        public int ChaletId { get; set; }
        [ForeignKey("ChaletId")]
        [ValidateNever]
        [JsonIgnore]
        public Chalet Chalet { get; set; }

        [Column(TypeName = "decimal(3, 2)")]
        public double AverageRating { get; set; }

        public int TotalReviews { get; set; }

        public int PositivePercent { get; set; }
        public int NeutralPercent { get; set; }
        public int NegativePercent { get; set; }

        public string? SentimentSummary { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}
