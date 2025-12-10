using RepositoryPattern.core.Interfaces;
using RepositoryPattern.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryPattern.core
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Author> Authors {  get; } 
        IGenericRepository<Book> Books { get; }

        int complete(); 
    }
}
