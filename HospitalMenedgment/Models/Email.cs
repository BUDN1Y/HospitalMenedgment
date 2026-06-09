using System;
using System.Collections.Generic;

namespace HospitalMenedgment.Models;

public partial class Email
{
    public int EmailId { get; set; }

    public string Email1 { get; set; } = null!;

    public int Id { get; set; }

    public virtual PatientPersonalDatum EmailNavigation { get; set; } = null!;
}
