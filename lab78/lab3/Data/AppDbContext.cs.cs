using Microsoft.EntityFrameworkCore;

namespace lab3.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<MovieCategory> MovieCategories { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public IEnumerable<object> Genres { get; internal set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Define table names explicitly (optional)
            modelBuilder.Entity<MovieCategory>().ToTable("MovieCategories");
            modelBuilder.Entity<Movie>().ToTable("Movies");

            // Relationship: One MovieCategory -> Many Movies
            modelBuilder.Entity<Movie>()
                .HasOne(m => m.MovieCategory)
                .WithMany(c => c.Movies)
                .HasForeignKey(m => m.CatId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete when Category is deleted

            // Optional: Index on 'CatId' for faster lookups (you can add this for frequently queried fields)
            modelBuilder.Entity<Movie>()
                .HasIndex(m => m.CatId)
                .HasDatabaseName("IX_Movie_CatId");

            // Optional: Set default values or constraints
            modelBuilder.Entity<Movie>()
                .Property(m => m.Mpoint)
                .HasDefaultValue(0f); // Default rating if not specified
        }
    }
}
