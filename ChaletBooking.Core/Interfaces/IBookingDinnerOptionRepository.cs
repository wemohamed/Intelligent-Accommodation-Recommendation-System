using ChaletBooking.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Core.Interfaces
{
    public interface IBookingDinnerOptionRepository : IRepository<BookingDinnerOption>
    {
        void RemoveRange(ICollection<BookingDinnerOption> bookingDinnerOptions);
        void Update(BookingDinnerOption entity);
    }
}
