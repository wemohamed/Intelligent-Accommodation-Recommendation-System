using ChaletBooking.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Core.Interfaces
{
    public interface IPartyCoordinatorRepository : IRepository<PartyCoordinator>
    {
        void Update(PartyCoordinator entity);
    }
}
