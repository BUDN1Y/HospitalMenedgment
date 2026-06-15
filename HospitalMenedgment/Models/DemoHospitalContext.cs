using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HospitalMenedgment.Models;

public partial class DemoHospitalContext : DbContext
{
    public DemoHospitalContext()
    {
    }

    public DemoHospitalContext(DbContextOptions<DemoHospitalContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<DoctorSchedule> DoctorSchedules { get; set; }

    public virtual DbSet<DoctorsAccount> DoctorsAccounts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-8OLGP4Q\\SQLEXPRESS;Database=Test;TrustServerCertificate=True;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.Property(e => e.DoctorsAccountId).HasColumnName("Doctors_accountId");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Specialization)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.DoctorsAccount).WithMany(p => p.Doctors)
                .HasForeignKey(d => d.DoctorsAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Doctors_Doctors_accounts");
        });

        modelBuilder.Entity<DoctorSchedule>(entity =>
        {
            entity.ToTable("DoctorSchedule");

            entity.HasOne(d => d.Doctor).WithMany(p => p.DoctorSchedules)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DoctorSchedule_Doctors");
        });

        modelBuilder.Entity<DoctorsAccount>(entity =>
        {
            entity.ToTable("Doctors_accounts");

            entity.Property(e => e.Login).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
