using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace workerbranch.Models;

public partial class CrudContext : DbContext
{
    public CrudContext()
    {
    }

    public CrudContext(DbContextOptions<CrudContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TBranch> TBranches { get; set; }

    public virtual DbSet<TWorker> TWorkers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-MUNIN10;Database=crud;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TBranch>(entity =>
        {
            entity.HasKey(e => e.Bid);

            entity.ToTable("t_branch");

            entity.Property(e => e.Bid).HasColumnName("bid");
            entity.Property(e => e.Bname)
                .HasMaxLength(50)
                .HasColumnName("bname");
        });

        modelBuilder.Entity<TWorker>(entity =>
        {
            entity.HasKey(e => e.Wid);

            entity.ToTable("t_worker");

            entity.Property(e => e.Wid).HasColumnName("wid");
            entity.Property(e => e.Bid).HasColumnName("bid");
            entity.Property(e => e.Wname)
                .HasMaxLength(50)
                .HasColumnName("wname");

            entity.HasOne(d => d.BidNavigation).WithMany(p => p.TWorkers)
                .HasForeignKey(d => d.Bid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_t_worker_t_branch");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
