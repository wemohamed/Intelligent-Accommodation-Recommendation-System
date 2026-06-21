using ChaletBooking.Core.Entities;

namespace ChaletBooking.Web.Services.Interface
{
    public interface IReviewService
    {
        bool CanUserReview(string userId, int chaletId, int? bookingId);
        void InvalidateCache(int chaletId);
        ChaletReviewSummary? GetCachedSummary(int chaletId);
        void RefreshSummary(int chaletId);
    }
}
