using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace KC.Logistica.API.Data;

public partial class LogisticaBdContext : DbContext
{
    public LogisticaBdContext()
    {
    }

    public LogisticaBdContext(DbContextOptions<LogisticaBdContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customers> Customers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=LogisticaBD;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customers>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Customer__3213E83FF4DA5667");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Direction)
                .HasMaxLength(200)
                .HasColumnName("direction");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
