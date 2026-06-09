using System;
using System.Collections.Generic;

namespace HospitalMenedgment.Models;

public partial class Doctor
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int DoctorsAccountId { get; set; }

    public string? Specialization { get; set; }

    public virtual ICollection<AppointmentSchedule> AppointmentSchedules { get; set; } = new List<AppointmentSchedule>();

    public virtual ICollection<DoctorSchedule> DoctorSchedules { get; set; } = new List<DoctorSchedule>();

    public virtual DoctorsAccount DoctorsAccount { get; set; } = null!;

    public virtual ICollection<MedicalDiagnosticProcedure> Mpds { get; set; } = new List<MedicalDiagnosticProcedure>();
}
