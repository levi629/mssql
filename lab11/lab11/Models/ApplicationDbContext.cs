using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace lab11.Models;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TClassroom> TClassrooms { get; set; }

    public virtual DbSet<TStudent> TStudents { get; set; }

    public virtual DbSet<TTeacher> TTeachers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-MUNIN10;Database=lab11;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TClassroom>(entity =>
        {
            entity.HasOne(d => d.TidNavigation).WithMany(p => p.TClassrooms)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_t_classroom_t_teacher");
        });

        modelBuilder.Entity<TStudent>(entity =>
        {
            entity.HasOne(d => d.CidNavigation).WithMany(p => p.TStudents)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_t_student_t_classroom");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
