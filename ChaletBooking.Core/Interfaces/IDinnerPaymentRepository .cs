using ChaletBooking.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Core.Interfaces
{
    public interface IDinnerPaymentRepository : IRepository<DinnerPayment>
    {
        IEnumerable<DinnerPayment> GetPaymentsByDateRange(DateTime startDate, DateTime endDate);
    }
}
