using Microsoft.EntityFrameworkCore;

namespace lab3.Models
{
    public class MyAppContext : DbContext
    {
        public MyAppContext(DbContextOptions<MyAppContext> options) : base(options) { }

        public DbSet<bagsh> bagsh_db { get; set; }
        public DbSet<degree> degree_db { get; set; }
    }
}
