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
    public class PartyCoordinatorRepository : Repository<PartyCoordinator>, IPartyCoordinatorRepository
    {
        private readonly ApplicationDbContext _db;

        public PartyCoordinatorRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(PartyCoordinator entity)
        {
            _db.PartyCoordinator.Update(entity);
        }
    }
}
