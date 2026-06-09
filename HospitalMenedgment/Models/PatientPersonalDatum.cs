using System;
using System.Collections.Generic;

namespace HospitalMenedgment.Models;

public partial class PatientPersonalDatum
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string SurName { get; set; } = null!;

    public string Patronymic { get; set; } = null!;

    public DateOnly? BirthDate { get; set; }

    public int? Gender { get; set; }

    public string? ResidentialAddress { get; set; }

    public string? Photo { get; set; }

    public string? PlaceWorck { get; set; }

    public int Passport { get; set; }

    public virtual ICollection<AppointmentSchedule> AppointmentSchedules { get; set; } = new List<AppointmentSchedule>();

    public virtual ICollection<Email> Emails { get; set; } = new List<Email>();

    public virtual Gender? GenderNavigation { get; set; }

    public virtual ICollection<MedicalDiagnosticProcedure> MedicalDiagnosticProcedures { get; set; } = new List<MedicalDiagnosticProcedure>();

    public virtual Passport PassportNavigation { get; set; } = null!;

    public virtual PatientRecord? PatientRecord { get; set; }

    public virtual ICollection<Phone> Phones { get; set; } = new List<Phone>();
}
