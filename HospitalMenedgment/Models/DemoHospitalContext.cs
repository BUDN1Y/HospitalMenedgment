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

    public virtual DbSet<AppointmentSchedule> AppointmentSchedules { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<DoctorSchedule> DoctorSchedules { get; set; }

    public virtual DbSet<DoctorsAccount> DoctorsAccounts { get; set; }

    public virtual DbSet<Email> Emails { get; set; }

    public virtual DbSet<Gender> Genders { get; set; }

    public virtual DbSet<MedicalDiagnosticProcedure> MedicalDiagnosticProcedures { get; set; }

    public virtual DbSet<MedicalHistory> MedicalHistories { get; set; }

    public virtual DbSet<MedicalProceduresDoctor> MedicalProceduresDoctors { get; set; }

    public virtual DbSet<Passport> Passports { get; set; }

    public virtual DbSet<PatientPersonalDatum> PatientPersonalData { get; set; }

    public virtual DbSet<PatientRecord> PatientRecords { get; set; }

    public virtual DbSet<Phone> Phones { get; set; }

    public virtual DbSet<ResultEvent> ResultEvents { get; set; }

    public virtual DbSet<TypesEvent> TypesEvents { get; set; }

   

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-8OLGP4Q\\SQLEXPRESS;Database=demo_hospital;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppointmentSchedule>(entity =>
        {
            entity.ToTable("Appointment_Schedule");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AppointmentDateTime).HasColumnType("datetime");
            entity.Property(e => e.IdPatientPd).HasColumnName("IdPatientPD");

            entity.HasOne(d => d.IdDoctorsNavigation).WithMany(p => p.AppointmentSchedules)
                .HasForeignKey(d => d.IdDoctors)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Appointment_Schedule_Doctors");

            entity.HasOne(d => d.IdPatientPdNavigation).WithMany(p => p.AppointmentSchedules)
                .HasForeignKey(d => d.IdPatientPd)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Appointment_Schedule_Patient_personal_data");
        });

       

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasIndex(e => e.DoctorsAccountId, "IX_Doctors").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DoctorsAccountId).HasColumnName("Doctors_accountID");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Specialization)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.DoctorsAccount).WithOne(p => p.Doctor)
                .HasForeignKey<Doctor>(d => d.DoctorsAccountId)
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

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Login).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(50);
        });

        modelBuilder.Entity<Email>(entity =>
        {
            entity.ToTable("Email");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Email1)
                .HasMaxLength(50)
                .HasColumnName("Email");
            entity.Property(e => e.EmailId).HasColumnName("EmailID");

            entity.HasOne(d => d.EmailNavigation).WithMany(p => p.Emails)
                .HasForeignKey(d => d.EmailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Email_Patient_personal_data");
        });

        modelBuilder.Entity<Gender>(entity =>
        {
            entity.ToTable("Gender");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.GenderName).HasMaxLength(50);
        });

        modelBuilder.Entity<MedicalDiagnosticProcedure>(entity =>
        {
            entity.ToTable("Medical-diagnostic_procedures");

            entity.HasIndex(e => e.ResultEvent, "IX_Medical-diagnostic_procedures").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DateEvent).HasColumnName("Date_event");
            entity.Property(e => e.NameEvents)
                .HasMaxLength(50)
                .HasColumnName("Name_events");
            entity.Property(e => e.PatientPd).HasColumnName("Patient_PD");
            entity.Property(e => e.Recommendations).HasMaxLength(50);
            entity.Property(e => e.ResultEvent).HasColumnName("Result_event");
            entity.Property(e => e.TypeEvent).HasColumnName("Type_event");

            entity.HasOne(d => d.PatientPdNavigation).WithMany(p => p.MedicalDiagnosticProcedures)
                .HasForeignKey(d => d.PatientPd)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Medical-diagnostic_procedures_Patient_personal_data");

            entity.HasOne(d => d.ResultEventNavigation).WithOne(p => p.MedicalDiagnosticProcedure)
                .HasForeignKey<MedicalDiagnosticProcedure>(d => d.ResultEvent)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Medical-diagnostic_procedures_Result_event");

            entity.HasOne(d => d.TypeEventNavigation).WithMany(p => p.MedicalDiagnosticProcedures)
                .HasForeignKey(d => d.TypeEvent)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Medical-diagnostic_procedures_Types_event");

            entity.HasMany(d => d.Doctors).WithMany(p => p.Mpds)
                .UsingEntity<Dictionary<string, object>>(
                    "DoctorMdp",
                    r => r.HasOne<Doctor>().WithMany()
                        .HasForeignKey("DoctorId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Doctor_MDP_Doctors"),
                    l => l.HasOne<MedicalDiagnosticProcedure>().WithMany()
                        .HasForeignKey("Mpdid")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Doctor_MDP_Medical-diagnostic_procedures"),
                    j =>
                    {
                        j.HasKey("Mpdid", "DoctorId");
                        j.ToTable("Doctor_MDP");
                        j.IndexerProperty<int>("Mpdid").HasColumnName("MPDID");
                        j.IndexerProperty<int>("DoctorId").HasColumnName("DoctorID");
                    });
        });

        modelBuilder.Entity<MedicalHistory>(entity =>
        {
            entity.ToTable("Medical_history");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.History).HasMaxLength(50);
            entity.Property(e => e.MedicalHistoryId).HasColumnName("Medical_historyID");

            entity.HasOne(d => d.MedicalHistoryNavigation).WithMany(p => p.MedicalHistories)
                .HasForeignKey(d => d.MedicalHistoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Medical_history_Patient_records");
        });

        modelBuilder.Entity<MedicalProceduresDoctor>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Medical_procedures_doctors");

            entity.Property(e => e.DoctorId).HasColumnName("DoctorID");
            entity.Property(e => e.Id).HasColumnName("ID");
        });

        modelBuilder.Entity<Passport>(entity =>
        {
            entity.ToTable("Passport");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Number).HasMaxLength(50);
            entity.Property(e => e.Series).HasMaxLength(50);
        });

        modelBuilder.Entity<PatientPersonalDatum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PatientPersonalData");

            entity.ToTable("Patient_personal_data");

            entity.HasIndex(e => e.Passport, "IX_Patient_personal_data").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BirthDate).HasColumnName("Birth_date");
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.Patronymic).HasMaxLength(50);
            entity.Property(e => e.Photo).HasMaxLength(50);
            entity.Property(e => e.PlaceWorck).HasMaxLength(50);
            entity.Property(e => e.ResidentialAddress)
                .HasMaxLength(50)
                .HasColumnName("Residential_address");
            entity.Property(e => e.SurName).HasMaxLength(50);

            entity.HasOne(d => d.GenderNavigation).WithMany(p => p.PatientPersonalData)
                .HasForeignKey(d => d.Gender)
                .HasConstraintName("FK_Patient_personal_data_Gender");

            entity.HasOne(d => d.PassportNavigation).WithOne(p => p.PatientPersonalDatum)
                .HasForeignKey<PatientPersonalDatum>(d => d.Passport)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Patient_personal_data_Passport");
        });

        modelBuilder.Entity<PatientRecord>(entity =>
        {
            entity.ToTable("Patient_records");

            entity.HasIndex(e => e.PatientPdId, "IX_Patient_records").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DateExpirationInsurancePolicy).HasColumnName("Date_expiration_insurance_policy");
            entity.Property(e => e.DateIssueMedicalCard).HasColumnName("Date_issue_medical_card");
            entity.Property(e => e.DateLastHospital).HasColumnName("Date_last_hospital");
            entity.Property(e => e.DateNextHospetal).HasColumnName("Date_next_hospetal");
            entity.Property(e => e.Diagnosis).HasMaxLength(50);
            entity.Property(e => e.InsuranceCompany).HasMaxLength(50);
            entity.Property(e => e.InsurancePolicyNumber)
                .HasMaxLength(50)
                .HasColumnName("Insurance_policy_number");
            entity.Property(e => e.MedicalCardNumber)
                .HasMaxLength(50)
                .HasColumnName("Medical_card_number");
            entity.Property(e => e.PatientPdId).HasColumnName("Patient_PD_ID");
            entity.Property(e => e.Ward).HasMaxLength(50);

            entity.HasOne(d => d.PatientPd).WithOne(p => p.PatientRecord)
                .HasForeignKey<PatientRecord>(d => d.PatientPdId)
                .HasConstraintName("FK_Patient_records_Patient_personal_data");
        });

        modelBuilder.Entity<Phone>(entity =>
        {
            entity.ToTable("Phone");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Number).HasMaxLength(50);
            entity.Property(e => e.PhoneId).HasColumnName("PhoneID");

            entity.HasOne(d => d.PhoneNavigation).WithMany(p => p.Phones)
                .HasForeignKey(d => d.PhoneId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Phone_Patient_personal_data1");
        });

        modelBuilder.Entity<ResultEvent>(entity =>
        {
            entity.ToTable("Result_event");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Result).HasMaxLength(50);
        });

        modelBuilder.Entity<TypesEvent>(entity =>
        {
            entity.ToTable("Types_event");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Type).HasMaxLength(50);
        });

        

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
