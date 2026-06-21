using ChaletBooking.Core.Entities;

namespace ChaletBooking.Core.Interfaces
{
    public interface IChaletReviewSummaryRepository : IRepository<ChaletReviewSummary>
    {
        void Update(ChaletReviewSummary entity);
    }
}
