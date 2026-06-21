using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Infrastructure.Data;

namespace ChaletBooking.Infrastructure.Repository
{
    public class ChaletReviewSummaryRepository : Repository<ChaletReviewSummary>, IChaletReviewSummaryRepository
    {
        private readonly ApplicationDbContext _db;

        public ChaletReviewSummaryRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(ChaletReviewSummary entity)
        {
            _db.ChaletReviewSummaries.Update(entity);
        }
    }
}
