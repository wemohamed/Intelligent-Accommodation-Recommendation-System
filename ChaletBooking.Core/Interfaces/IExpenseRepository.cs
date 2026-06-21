using ChaletBooking.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Core.Interfaces
{
    public interface IExpenseRepository : IRepository<Expense>
    {
        IQueryable<Expense> GetQueryable(string includeProperties = "");
        void Update(Expense entity);
    }
}
