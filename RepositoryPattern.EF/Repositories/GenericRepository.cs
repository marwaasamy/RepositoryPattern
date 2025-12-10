using Microsoft.EntityFrameworkCore;
using RepositoryPattern.Consts;
using RepositoryPattern.core.Interfaces;
using System.Linq.Expressions;


namespace RepositoryPattern.EF.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {

        private readonly DBcontext _context;

        public GenericRepository(DBcontext context)
        {
            _context = context;   
        }

        public async Task<T> AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            return entity;
        }

        public async Task DeleteAsync(T entity)
        {
                _context.Set<T>().Remove(entity);
            
        }

        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> criteria, 
            string[]? includes = null, int? skip = null, int? take = null, 
            Expression<Func<T, object>>? orderBy = null, string orderByDirection = "ASC")
        {
            IQueryable<T> query = _context.Set<T>().Where(criteria);
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            if (take.HasValue)
            {
                query.Take(take.Value);
            }

            if (skip.HasValue)
            {
                query.Skip(skip.Value);
            }

            if(orderBy != null)
            {
                if(orderByDirection == OrderBy.Ascending)
                {
                    query = query.OrderBy(orderBy);
                }
                else
                {
                    query = query.OrderByDescending(orderBy);
                }
            }

            return await query.ToListAsync();
        }

        public async Task<T> GetAsync (Expression<Func<T, bool>> predicate, string[]? includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if(includes != null)
            {
                foreach(var include in includes)
                {
                    query = query.Include(include);
                }
            }
            return await query.SingleOrDefaultAsync(predicate) ;
        }


        public async Task UpdateAsync(T entity)
        {
            _context.Set<T>().Update(entity);
        }

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }

    }
}
