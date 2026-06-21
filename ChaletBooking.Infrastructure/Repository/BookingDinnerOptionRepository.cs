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
    public class BookingDinnerOptionRepository : Repository<BookingDinnerOption>, IBookingDinnerOptionRepository
    {
        private readonly ApplicationDbContext _db;

        public BookingDinnerOptionRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void RemoveRange(ICollection<BookingDinnerOption> bookingDinnerOptions)
        {
            _db.BookingDinnerOptions.RemoveRange(bookingDinnerOptions);
        }

        public void Update(BookingDinnerOption entity)
        {
            _db.BookingDinnerOptions.Update(entity);
        }
    }
}
