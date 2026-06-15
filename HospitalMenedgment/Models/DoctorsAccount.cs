using System;
using System.Collections.Generic;

namespace HospitalMenedgment.Models;

public partial class DoctorsAccount
{
    public int Id { get; set; }

    public string Password { get; set; } = null!;

    public string Login { get; set; } = null!;

    public virtual ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}
