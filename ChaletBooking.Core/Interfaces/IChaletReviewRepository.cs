using ChaletBooking.Core.Entities;

namespace ChaletBooking.Core.Interfaces
{
    public interface IChaletReviewRepository : IRepository<ChaletReview>
    {
        void Update(ChaletReview entity);
    }
}
