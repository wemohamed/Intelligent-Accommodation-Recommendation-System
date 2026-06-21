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
    public class ExpenseCategoryRepository : Repository<ExpenseCategory>, IExpenseCategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public ExpenseCategoryRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(ExpenseCategory entity)
        {
            _db.ExpenseCategories.Update(entity);
        }
    }
}
