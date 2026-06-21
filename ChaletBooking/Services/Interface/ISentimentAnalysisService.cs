using ChaletBooking.Core.Entities;
using System.Collections.Generic;

namespace ChaletBooking.Web.Services.Interface
{
    public class SentimentResult
    {
        public double Score { get; set; }
        public string Label { get; set; } // "Positive", "Neutral", "Negative"
    }

    public interface ISentimentAnalysisService
    {
        SentimentResult AnalyzeSentiment(string text, int? rating = null);
        string GenerateSummary(IEnumerable<ChaletReview> approvedReviews);
    }
}
