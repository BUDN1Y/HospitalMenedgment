using System;
using System.Collections.Generic;

namespace HospitalMenedgment.Models;

public partial class DoctorSchedule
{
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public DateOnly WorkDate { get; set; }

    public byte StartTime { get; set; }

    public byte EndTime { get; set; }

    public virtual Doctor Doctor { get; set; } = null!;
}
