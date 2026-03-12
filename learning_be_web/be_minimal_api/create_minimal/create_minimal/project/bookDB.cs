using Microsoft.EntityFrameworkCore;

namespace create_minimal.project
{
    public class bookDB:DbContext
    {
        public bookDB(DbContextOptions<bookDB> options)
    : base(options) { }

        public DbSet<book> Todos => Set<book>();
    }
}
