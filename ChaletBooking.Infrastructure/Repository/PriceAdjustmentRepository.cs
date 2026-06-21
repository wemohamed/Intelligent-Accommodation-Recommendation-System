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
    public class PriceAdjustmentRepository : Repository<PriceAdjustment>, IPriceAdjustmentRepository
    {
        private readonly ApplicationDbContext _db;

        public PriceAdjustmentRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(PriceAdjustment entity)
        {
            _db.PriceAdjustments.Update(entity);
        }
    }
}
