using ChaletBooking.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Core.Interfaces
{
    public interface IBookingSecurityDepositRepository : IRepository<BookingSecurityDeposit>
    {
        void Update(BookingSecurityDeposit entity);
    }
}
