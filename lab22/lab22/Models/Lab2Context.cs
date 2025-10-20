using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace lab22.Models;

public partial class Lab2Context : DbContext
{
    public Lab2Context()
    {
    }

    public Lab2Context(DbContextOptions<Lab2Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<Worker> Workers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-MUNIN10; Database=lab2; Integrated Security=True; TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(e => e.Bid);

            entity.ToTable("Branch");

            entity.Property(e => e.Bid).HasColumnName("bid");
            entity.Property(e => e.Bname)
                .HasMaxLength(50)
                .HasColumnName("bname");
        });

        modelBuilder.Entity<Worker>(entity =>
        {
            entity.HasKey(e => e.Wid);

            entity.ToTable("worker");

            entity.Property(e => e.Wid).HasColumnName("wid");
            entity.Property(e => e.Bid).HasColumnName("bid");
            entity.Property(e => e.Wname)
                .HasMaxLength(50)
                .HasColumnName("wname");

            entity.HasOne(d => d.BidNavigation).WithMany(p => p.Workers)
                .HasForeignKey(d => d.Bid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_worker_worker");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
