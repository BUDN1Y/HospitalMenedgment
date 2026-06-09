using System;
using System.Collections.Generic;

namespace HospitalMenedgment.Models;

public partial class MedicalDiagnosticProcedure
{
    public DateOnly DateEvent { get; set; }

    public int Id { get; set; }

    public int TypeEvent { get; set; }

    public string NameEvents { get; set; } = null!;

    public int ResultEvent { get; set; }

    public string Recommendations { get; set; } = null!;

    public int PatientPd { get; set; }

    public virtual PatientPersonalDatum PatientPdNavigation { get; set; } = null!;

    public virtual ResultEvent ResultEventNavigation { get; set; } = null!;

    public virtual TypesEvent TypeEventNavigation { get; set; } = null!;

    public virtual ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}
