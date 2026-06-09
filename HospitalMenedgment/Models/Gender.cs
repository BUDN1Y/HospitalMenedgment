using System;
using System.Collections.Generic;

namespace HospitalMenedgment.Models;

public partial class Gender
{
    public int Id { get; set; }

    public string GenderName { get; set; } = null!;

    public virtual ICollection<PatientPersonalDatum> PatientPersonalData { get; set; } = new List<PatientPersonalDatum>();
}
