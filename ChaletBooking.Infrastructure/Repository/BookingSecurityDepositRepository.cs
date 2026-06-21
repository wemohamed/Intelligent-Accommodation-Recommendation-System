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
    public class BookingSecurityDepositRepository : Repository<BookingSecurityDeposit>, IBookingSecurityDepositRepository
    {
        private readonly ApplicationDbContext _db;

        public BookingSecurityDepositRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(BookingSecurityDeposit entity)
        {
            _db.BookingSecurityDeposits.Update(entity);
        }
    }
}
