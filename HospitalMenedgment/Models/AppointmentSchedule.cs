using System;
using System.Collections.Generic;

namespace HospitalMenedgment.Models;

public partial class AppointmentSchedule
{
    public int IdDoctors { get; set; }

    public int IdPatientPd { get; set; }

    public int Id { get; set; }

    public DateTime AppointmentDateTime { get; set; }

    public virtual Doctor IdDoctorsNavigation { get; set; } = null!;

    public virtual PatientPersonalDatum IdPatientPdNavigation { get; set; } = null!;
}
