using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CoreApisWithGlobalDBForjenkins.Models;

public partial class CoreapidbContext : DbContext
{
    public CoreapidbContext()
    {
    }

    public CoreapidbContext(DbContextOptions<CoreapidbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblProduct> TblProducts { get; set; }

    public virtual DbSet<TblProduct1> TblProducts1 { get; set; }

    public virtual DbSet<TblstudentDetail> TblstudentDetails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=89.106.69.104;Database=coreapidb;User Id=coreapiuser;Password=P0wersh#t#2026;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("coreapiuser");

        modelBuilder.Entity<TblProduct>(entity =>
        {
            entity.HasKey(e => e.ProductId);
        });

        modelBuilder.Entity<TblProduct1>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__tblProdu__B40CC6CD9AE61534");

            entity.ToTable("tblProducts", "dbo");

            entity.Property(e => e.ProductName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblstudentDetail>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__tblstude__2A33069A6E0ABE11");

            entity.ToTable("tblstudent_details", "dbo");

            entity.Property(e => e.StudentId).HasColumnName("student_id");
            entity.Property(e => e.City)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("city");
            entity.Property(e => e.EmailAddress)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email_address");
            entity.Property(e => e.MobileNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("mobile_number");
            entity.Property(e => e.StudentName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("student_name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
