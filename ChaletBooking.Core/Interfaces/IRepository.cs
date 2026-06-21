using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ChaletBooking.Core.Interfaces
{
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll(Expression<Func<T, bool>>? filter = null, string? includeProperties = null, bool tracked = false);
        // New lambda-based overloads
        IEnumerable<T> GetAll(
            Expression<Func<T, bool>>? filter = null,
            bool tracked = false,
            bool splitQuery = false,
            params Expression<Func<T, object>>[] includes);

        T Get(Expression<Func<T, bool>> filter, string? includeProperties = null, bool tracked = false);
        // New overload
        T Get(
            Expression<Func<T, bool>> filter,
            bool tracked = false,
            bool splitQuery = false,
            params Expression<Func<T, object>>[] includes);
        void Add(T entity);
        void Remove(T entity);
        bool Any(Expression<Func<T, bool>>? filter = null);
        int Count(Expression<Func<T, bool>>? filter = null);
    }
}
