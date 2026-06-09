using System;
using System.Collections.Generic;

namespace HospitalMenedgment.Models;

public partial class ResultEvent
{
    public int Id { get; set; }

    public string Result { get; set; } = null!;

    public virtual MedicalDiagnosticProcedure? MedicalDiagnosticProcedure { get; set; }
}
