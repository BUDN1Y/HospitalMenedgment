using System;
using System.Collections.Generic;

namespace HospitalMenedgment.Models;

public partial class Passport
{
    public int Id { get; set; }

    public string Number { get; set; } = null!;

    public string Series { get; set; } = null!;

    public virtual PatientPersonalDatum? PatientPersonalDatum { get; set; }
}
