using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Infrastructure.Data;

namespace ChaletBooking.Infrastructure.Repository
{
    public class ChaletMainAmenityRepository : Repository<ChaletMainAmenity>, IChaletMainAmenityRepository
    {
        public ChaletMainAmenityRepository(ApplicationDbContext db) : base(db) { }
    }
}
