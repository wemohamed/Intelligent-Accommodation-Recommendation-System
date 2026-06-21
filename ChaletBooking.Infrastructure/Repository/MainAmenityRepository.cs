using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Infrastructure.Repository
{
    public class MainAmenityRepository : Repository<MainAmenity>, IMainAmenityRepository
    {
        private readonly ApplicationDbContext _db;

        public MainAmenityRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(MainAmenity entity)
        {
            _db.MainAmenities.Update(entity);
        }
    }
}
