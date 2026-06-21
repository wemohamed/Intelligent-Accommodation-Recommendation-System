using ChaletBooking.Core.Entities;

namespace ChaletBooking.Web.Services.Interface
{
    public record ChaletRatingSnapshot(double AverageRating, int TotalReviews, double Score);

    public record ChaletRecommendation(Chalet Chalet, ChaletRatingSnapshot Rating);

    public interface IRecommendationService
    {
        IReadOnlyList<ChaletRecommendation> GetRecommended(int count);
        IReadOnlyDictionary<int, ChaletRatingSnapshot> GetRatingSnapshots(IEnumerable<int> chaletIds);
    }
}
