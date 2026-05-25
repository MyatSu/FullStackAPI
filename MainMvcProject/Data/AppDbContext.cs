using Microsoft.EntityFrameworkCore;
using MainMvcProject.Models;

namespace MainMvcProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Person> Persons => Set<Person>();
    }
}
