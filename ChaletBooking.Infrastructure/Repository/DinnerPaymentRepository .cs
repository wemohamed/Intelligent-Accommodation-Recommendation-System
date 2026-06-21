using Microsoft.EntityFrameworkCore;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Infrastructure.Data;
using ChaletBooking.Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ChaletBooking.Infrastructure.Repositories
{
    public class DinnerPaymentRepository : Repository<DinnerPayment>, IDinnerPaymentRepository
    {
        private readonly ApplicationDbContext _db;

        public DinnerPaymentRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public IEnumerable<DinnerPayment> GetPaymentsByDateRange(DateTime startDate, DateTime endDate)
        {
            // Ensure end date is at the end of the day
            endDate = endDate.AddHours(23).AddMinutes(59).AddSeconds(59);

            return _db.DinnerPayments
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)
                .OrderByDescending(p => p.PaymentDate)
                .ToList();
        }
    }
}