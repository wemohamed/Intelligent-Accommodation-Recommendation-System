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
    public class TermsConditionsRepository : Repository<TermsConditions>, ITermsConditionsRepository
    {
        private readonly ApplicationDbContext _db;

        public TermsConditionsRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(TermsConditions entity)
        {
            _db.TermsConditions.Update(entity);
        }
    }

}
