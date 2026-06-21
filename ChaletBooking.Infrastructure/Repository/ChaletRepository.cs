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
    public class ChaletRepository : Repository<Chalet>, IChaletRepository
    {
        private readonly ApplicationDbContext _db;

        public ChaletRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(Chalet entity)
        {
            _db.Chalets.Update(entity);
        }
    }
}
