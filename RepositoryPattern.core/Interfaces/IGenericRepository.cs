using RepositoryPattern.Consts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryPattern.core.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetAsync (Expression<Func<T, bool>>? criteria = null, string[]? includes = null);
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? criteria=null,
            string[]? includes = null, int pageNumber = 1, int pageSize = 0,
            Expression<Func<T, object>>? orderBy = null, string orderByDirection = OrderBy.Ascending);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task SaveChanges();
    }
}
