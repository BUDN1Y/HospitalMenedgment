using System;
using System.Collections.Generic;

namespace HospitalMenedgment.Models;

public partial class Phone
{
    public int PhoneId { get; set; }

    public string Number { get; set; } = null!;

    public int Id { get; set; }

    public virtual PatientPersonalDatum PhoneNavigation { get; set; } = null!;
}
