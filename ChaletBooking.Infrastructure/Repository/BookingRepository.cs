using Microsoft.EntityFrameworkCore;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static ChaletBooking.Core.Entities.Booking;

namespace ChaletBooking.Infrastructure.Repository
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        private readonly ApplicationDbContext _db;

        public BookingRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Booking>> GetAllAsync(Expression<Func<Booking, bool>> predicate)
        {
            return await _db.Bookings.Where(predicate).ToListAsync();
        }

        public void Update(Booking entity)
        {
            _db.Bookings.Update(entity);
        }

        // New method to return IQueryable for filtered queries
        public IQueryable<Booking> GetQueryable(string includeProperties = null)
        {
            IQueryable<Booking> query = _db.Bookings;

            if (!string.IsNullOrWhiteSpace(includeProperties))
            {
                foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp);
                }
            }

            return query;
        }
    }
}