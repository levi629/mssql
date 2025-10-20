using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace lab9.Models;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TCategory> TCategories { get; set; }

    public virtual DbSet<TMovie> TMovies { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-MUNIN10;Database=lab9;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure the relationship between TMovie and TCategory
        modelBuilder.Entity<TMovie>(entity =>
        {
            entity.HasOne(d => d.CidNavigation)
                  .WithMany(p => p.TMovies)
                  .OnDelete(DeleteBehavior.ClientSetNull)  // Do not delete movies if category is deleted
                  .HasConstraintName("FK_t_movie_t_category"); // Foreign key constraint name
        });

        // If you have additional configurations to make, call the partial method
        OnModelCreatingPartial(modelBuilder);
    }


    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    public async Task CreateMovieAsync(string movieName, int categoryId)
    {
        await Database.ExecuteSqlRawAsync("EXEC sp_CreateMovie @mname = {0}, @cid = {1}", movieName, categoryId);
    }

    // Call stored procedure to get all movies
    public async Task<List<TMovie>> GetAllMoviesAsync()
    {
        return await TMovies.FromSqlRaw("EXEC sp_GetAllMovies").ToListAsync();
    }

    // Call stored procedure to get movie by ID
    public async Task<TMovie> GetMovieByIdAsync(int movieId)
    {
        return await TMovies.FromSqlRaw("EXEC sp_GetMovieById @mid = {0}", movieId).FirstOrDefaultAsync();
    }

    // Call stored procedure to update a movie
    public async Task UpdateMovieAsync(int movieId, string movieName, int categoryId)
    {
        await Database.ExecuteSqlRawAsync("EXEC sp_UpdateMovie @mid = {0}, @mname = {1}, @cid = {2}", movieId, movieName, categoryId);
    }

    // Call stored procedure to delete a movie
    public async Task DeleteMovieAsync(int movieId)
    {
        await Database.ExecuteSqlRawAsync("EXEC sp_DeleteMovie @mid = {0}", movieId);
    }

    // Call stored procedure for creating a category
    public async Task CreateCategoryAsync(string categoryName)
    {
        await Database.ExecuteSqlRawAsync("EXEC sp_CreateCategory @cname = {0}", categoryName);
    }

    // Call stored procedure to get all categories
    public async Task<List<TCategory>> GetAllCategoriesAsync()
    {
        return await TCategories.FromSqlRaw("EXEC sp_GetAllCategories").ToListAsync();
    }

    // Call stored procedure to get category by ID
    public async Task<TCategory> GetCategoryByIdAsync(int categoryId)
    {
        return await TCategories.FromSqlRaw("EXEC sp_GetCategoryById @cid = {0}", categoryId).FirstOrDefaultAsync();
    }

    // Call stored procedure to update a category
    public async Task UpdateCategoryAsync(int categoryId, string categoryName)
    {
        await Database.ExecuteSqlRawAsync("EXEC sp_UpdateCategory @cid = {0}, @cname = {1}", categoryId, categoryName);
    }

    // Call stored procedure to delete a category
    public async Task DeleteCategoryAsync(int categoryId)
    {
        await Database.ExecuteSqlRawAsync("EXEC sp_DeleteCategory @cid = {0}", categoryId);
    }
}
