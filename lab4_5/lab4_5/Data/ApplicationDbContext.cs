using lab4_5.Models;
using Microsoft.EntityFrameworkCore;

namespace lab4_5.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Worker> Workers { get; set; }
        public DbSet<Branch> Branches { get; set; }
    }
}
