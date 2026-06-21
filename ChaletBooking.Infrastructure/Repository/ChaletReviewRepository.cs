using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Infrastructure.Data;

namespace ChaletBooking.Infrastructure.Repository
{
    public class ChaletReviewRepository : Repository<ChaletReview>, IChaletReviewRepository
    {
        private readonly ApplicationDbContext _db;

        public ChaletReviewRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(ChaletReview entity)
        {
            _db.ChaletReviews.Update(entity);
        }
    }
}
