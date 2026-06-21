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
    public class DinnerOptionRepository : Repository<DinnerOption>, IDinnerOptionRepository
    {
        private readonly ApplicationDbContext _db;

        public DinnerOptionRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(DinnerOption entity)
        {
            _db.DinnerOptions.Update(entity);
        }
    }
}
