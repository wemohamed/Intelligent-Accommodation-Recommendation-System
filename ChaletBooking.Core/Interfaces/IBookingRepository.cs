using ChaletBooking.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Core.Interfaces
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<IEnumerable<Booking>> GetAllAsync(Expression<Func<Booking, bool>> predicate);
        void Update(Booking entity);

        IQueryable<Booking> GetQueryable(string includeProperties = null);
    }
}