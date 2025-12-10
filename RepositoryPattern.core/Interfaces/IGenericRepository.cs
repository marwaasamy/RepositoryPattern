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
        Task<T> GetAsync (Expression<Func<T, bool>> predicate, string[]? includes = null);
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> criteria, string[]? includes = null, int? skip = null, 
            int? take = null,
            Expression<Func<T, object>>? orderBy = null,
            string? orderByDirection = OrderBy.Ascending);
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);

        Task SaveChanges();
    }
}
