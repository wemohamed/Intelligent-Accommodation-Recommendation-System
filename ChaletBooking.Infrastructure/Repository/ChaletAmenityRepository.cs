using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Infrastructure.Data;

namespace ChaletBooking.Infrastructure.Repository
{
    public class ChaletAmenityRepository : Repository<ChaletAmenity>, IChaletAmenityRepository
    {
        public ChaletAmenityRepository(ApplicationDbContext db) : base(db) { }
    }
}
