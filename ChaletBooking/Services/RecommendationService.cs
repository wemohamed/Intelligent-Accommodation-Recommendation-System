using ChaletBooking.Core.Interfaces;
using ChaletBooking.Web.Services.Interface;
using Microsoft.Extensions.Caching.Memory;

namespace ChaletBooking.Web.Services
{
    public class RecommendationService : IRecommendationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _cache;

        private const int SmoothingPrior = 5;
        private const double BayesianWeight = 0.7;
        private const double SentimentWeight = 0.3;
        private const string CacheKey = "Recommendations_All";

        public RecommendationService(IUnitOfWork unitOfWork, IMemoryCache cache)
        {
            _unitOfWork = unitOfWork;
            _cache = cache;
        }

        public IReadOnlyList<ChaletRecommendation> GetRecommended(int count)
        {
            var all = GetOrBuildRankedList();
            if (!all.Any()) return Array.Empty<ChaletRecommendation>();

            // Calculate a dynamic quality threshold based on the global mean
            // We only want to recommend chalets that are statistically "Above Average"
            var reviewed = all.Where(r => r.Rating.TotalReviews > 0).ToList();
            double threshold = reviewed.Any() ? reviewed.Average(r => r.Rating.Score) : 3.0;

            // Strict Quality Gate:
            // 1. Must have real reviews
            // 2. Must be rated 4.0 or higher (The "Positive" check)
            // 3. Must have a Bayesian score at or above the threshold
            return all.Where(r => r.Rating.TotalReviews > 0 && 
                                 r.Rating.AverageRating >= 4.0 && 
                                 r.Rating.Score >= threshold)
                      .Take(count)
                      .ToList();
        }

        public IReadOnlyDictionary<int, ChaletRatingSnapshot> GetRatingSnapshots(IEnumerable<int> chaletIds)
        {
            var all = GetOrBuildRankedList();
            var ids = chaletIds.ToHashSet();
            return all
                .Where(r => ids.Contains(r.Chalet.Id))
                .ToDictionary(r => r.Chalet.Id, r => r.Rating);
        }

        private IReadOnlyList<ChaletRecommendation> GetOrBuildRankedList()
        {
            var chalets = _unitOfWork.Chalet.GetAll(tracked: false).ToList();
            if (!chalets.Any()) return Array.Empty<ChaletRecommendation>();

            var summaries = _unitOfWork.ChaletReviewSummary
                .GetAll(tracked: false)
                .ToDictionary(s => s.ChaletId);

            return BuildRankedList(chalets, summaries);
        }

        private IReadOnlyList<ChaletRecommendation> BuildRankedList(List<ChaletBooking.Core.Entities.Chalet> chalets, Dictionary<int, ChaletBooking.Core.Entities.ChaletReviewSummary> summaries)
        {
            // Weighted global mean across all chalets that have reviews
            var reviewed = summaries.Values.Where(s => s.TotalReviews > 0).ToList();
            double globalMean = reviewed.Count > 0
                ? reviewed.Sum(s => s.AverageRating * s.TotalReviews) / reviewed.Sum(s => s.TotalReviews)
                : 3.0;

            var scored = chalets.Select(chalet =>
            {
                summaries.TryGetValue(chalet.Id, out var summary);
                double avgRating = summary?.AverageRating ?? 0;
                int totalReviews = summary?.TotalReviews ?? 0;

                // Bayesian smoothing: pulls outliers toward the global mean
                // A single 5-star review won't beat 50 four-point-seven reviews
                double bayesian = (avgRating * totalReviews + globalMean * SmoothingPrior)
                                  / (totalReviews + SmoothingPrior);

                // Sentiment component: rescale PositivePercent - NegativePercent
                // from [-100, 100] to [1, 5] so it's on the same scale as the rating
                double sentimentRaw = summary != null
                    ? summary.PositivePercent - summary.NegativePercent
                    : 0;
                double sentimentScaled = 1.0 + 4.0 * (sentimentRaw + 100.0) / 200.0;

                double finalScore = totalReviews > 0
                    ? BayesianWeight * bayesian + SentimentWeight * sentimentScaled
                    : globalMean * 0.5;

                var snapshot = new ChaletRatingSnapshot(avgRating, totalReviews, finalScore);
                return new ChaletRecommendation(chalet, snapshot);
            })
            .OrderByDescending(r => r.Rating.Score)
            .ToList();

            return scored;
        }
    }
}
