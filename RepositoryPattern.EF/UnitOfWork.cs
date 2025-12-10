using RepositoryPattern.core;
using RepositoryPattern.core.Interfaces;
using RepositoryPattern.core.Models;
using RepositoryPattern.EF.Repositories;

namespace RepositoryPattern.EF
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DBcontext _context;
        public IGenericRepository<Author> Authors { get; private set; }
        public IGenericRepository<Book> Books { get; private set; }

        public UnitOfWork(DBcontext context)
        {
            _context = context;
            Authors = new GenericRepository<Author>(_context);
            Books = new GenericRepository<Book>(_context);
        }
        
        public int complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
