using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Web.Services.Interface;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;

namespace ChaletBooking.Web.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _cache;
        private readonly ISentimentAnalysisService _sentimentService;
        private readonly ISiteConfigurationService _siteConfig;
        private readonly ILogger<ReviewService> _logger;

        public ReviewService(
            IUnitOfWork unitOfWork,
            IMemoryCache cache,
            ISentimentAnalysisService sentimentService,
            ISiteConfigurationService siteConfig,
            ILogger<ReviewService> logger)
        {
            _unitOfWork = unitOfWork;
            _cache = cache;
            _sentimentService = sentimentService;
            _siteConfig = siteConfig;
            _logger = logger;
        }

        public bool CanUserReview(string userId, int chaletId, int? bookingId)
        {
            // If a specific bookingId is provided, verify it belongs to this chalet
            // and hasn't already been reviewed by this user
            if (bookingId.HasValue)
            {
                var booking = _unitOfWork.Booking.Get(b =>
                    b.Id == bookingId.Value &&
                    b.ChaletId == chaletId &&
                    b.Status == BookingStatus.Completed);

                if (booking == null) return false;

                bool alreadyReviewed = _unitOfWork.ChaletReview.Any(r =>
                    r.BookingId == bookingId.Value &&
                    r.GuestUserId == userId);
                return !alreadyReviewed;
            }

            // Without bookingId: allow submission (moderation will catch abuse)
            return true;
        }

        public void InvalidateCache(int chaletId)
        {
            _cache.Remove($"ReviewSummary_{chaletId}");
            _cache.Remove($"ReviewFirstPage_{chaletId}");
        }

        public ChaletReviewSummary? GetCachedSummary(int chaletId)
        {
            if (_cache.TryGetValue($"ReviewSummary_{chaletId}", out ChaletReviewSummary cached))
                return cached;

            var summary = _unitOfWork.ChaletReviewSummary.Get(s => s.ChaletId == chaletId);
            if (summary != null)
            {
                _cache.Set($"ReviewSummary_{chaletId}", summary,
                    new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromHours(1)));
            }
            return summary;
        }

        public void RefreshSummary(int chaletId)
        {
            try
            {
                var approvedReviews = _unitOfWork.ChaletReview
                    .GetAll(r => r.ChaletId == chaletId && r.Status == ReviewStatus.Approved)
                    .ToList();

                var summary = _unitOfWork.ChaletReviewSummary.Get(s => s.ChaletId == chaletId);
                bool isNew = summary == null;

                if (isNew)
                    summary = new ChaletReviewSummary { ChaletId = chaletId };

                summary.TotalReviews = approvedReviews.Count;
                summary.AverageRating = approvedReviews.Count > 0
                    ? Math.Round(approvedReviews.Average(r => r.Rating), 2)
                    : 0;
                summary.LastUpdated = DateTime.Now;

                var labeled = approvedReviews.Where(r => r.SentimentLabel != null).ToList();
                if (labeled.Count > 0)
                {
                    summary.PositivePercent = (int)Math.Round(labeled.Count(r => r.SentimentLabel == "Positive") * 100.0 / labeled.Count);
                    summary.NeutralPercent = (int)Math.Round(labeled.Count(r => r.SentimentLabel == "Neutral") * 100.0 / labeled.Count);
                    summary.NegativePercent = (int)Math.Round(labeled.Count(r => r.SentimentLabel == "Negative") * 100.0 / labeled.Count);
                }

                var config = _siteConfig.GetConfigurationAsync().GetAwaiter().GetResult();
                if (config.IsSentimentAnalysisEnabled && approvedReviews.Count > 0)
                    summary.SentimentSummary = _sentimentService.GenerateSummary(approvedReviews);
                else
                    summary.SentimentSummary = null;

                if (isNew)
                    _unitOfWork.ChaletReviewSummary.Add(summary);
                else
                    _unitOfWork.ChaletReviewSummary.Update(summary);

                _unitOfWork.Save();

                _cache.Set($"ReviewSummary_{chaletId}", summary,
                    new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromHours(1)));
                _cache.Remove($"ReviewFirstPage_{chaletId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to refresh review summary for chalet {ChaletId}", chaletId);
            }
        }
    }
}
