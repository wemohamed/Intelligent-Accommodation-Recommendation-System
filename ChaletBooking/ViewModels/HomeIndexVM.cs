using ChaletBooking.Core.Entities;
using ChaletBooking.Web.Services.Interface;

namespace ChaletBooking.Web.ViewModels
{
    public class HomeIndexVM
    {
        public IEnumerable<Chalet> AllChalets { get; set; } = Enumerable.Empty<Chalet>();
        public IReadOnlyList<ChaletRecommendation> Recommended { get; set; } = Array.Empty<ChaletRecommendation>();
        public IReadOnlyDictionary<int, ChaletRatingSnapshot> Ratings { get; set; } = new Dictionary<int, ChaletRatingSnapshot>();
    }
}
