using System;
using System.Collections.Generic;

namespace HospitalMenedgment.Models;

public partial class MedicalHistory
{
    public int Id { get; set; }

    public int MedicalHistoryId { get; set; }

    public string History { get; set; } = null!;

    public virtual PatientRecord MedicalHistoryNavigation { get; set; } = null!;
}
