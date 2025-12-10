using Microsoft.EntityFrameworkCore;
using RepositoryPattern.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryPattern.EF
{
    public class DBcontext : DbContext
    {
        public DBcontext(DbContextOptions<DBcontext> options):base(options) {
        
        }

        public DbSet<Author> Authors { get; set; }

        public DbSet<Book> Books { get; set; }

    }
}
