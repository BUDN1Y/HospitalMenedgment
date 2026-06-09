using System;
using System.Collections.Generic;

namespace HospitalMenedgment.Models;

public partial class TypesEvent
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;

    public virtual ICollection<MedicalDiagnosticProcedure> MedicalDiagnosticProcedures { get; set; } = new List<MedicalDiagnosticProcedure>();
}
