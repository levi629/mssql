using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Crud.Models;

public partial class TestContext : DbContext
{
    public TestContext()
    {
    }

    public TestContext(DbContextOptions<TestContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DboTBranch> DboTBranches { get; set; }

    public virtual DbSet<TBranch> TBranches { get; set; }

    public virtual DbSet<TWorker> TWorkers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-MUNIN10;Database=test;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DboTBranch>(entity =>
        {
            entity.HasKey(e => e.Bid).HasName("PK__t_branch__DE90ADE79EAC85E8");

            entity.ToTable("dbo.t_branch");

            entity.Property(e => e.Bid).HasColumnName("bid");
            entity.Property(e => e.Bname)
                .HasMaxLength(50)
                .HasColumnName("bname");
        });

        modelBuilder.Entity<TBranch>(entity =>
        {
            entity.HasKey(e => e.Bid);

            entity.ToTable("t_branch");

            entity.Property(e => e.Bid)
                .ValueGeneratedNever()
                .HasColumnName("bid");
            entity.Property(e => e.Bname)
                .HasMaxLength(50)
                .HasColumnName("bname");
        });

        modelBuilder.Entity<TWorker>(entity =>
        {
            entity.HasKey(e => e.Wid);

            entity.ToTable("t_worker");

            entity.Property(e => e.Wid)
                .ValueGeneratedNever()
                .HasColumnName("wid");
            entity.Property(e => e.Bid).HasColumnName("bid");
            entity.Property(e => e.Wname)
                .HasMaxLength(50)
                .HasColumnName("wname");

            entity.HasOne(d => d.WidNavigation).WithOne(p => p.TWorker)
                .HasForeignKey<TWorker>(d => d.Wid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_t_worker_t_branch");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
