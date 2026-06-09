using System;
using System.Collections.Generic;

namespace HospitalMenedgment.Models;

public partial class PatientRecord
{
    public int Id { get; set; }

    public string MedicalCardNumber { get; set; } = null!;

    public DateOnly? DateIssueMedicalCard { get; set; }

    public DateOnly? DateLastHospital { get; set; }

    public DateOnly? DateNextHospetal { get; set; }

    public string? InsurancePolicyNumber { get; set; }

    public DateOnly? DateExpirationInsurancePolicy { get; set; }

    public string? Diagnosis { get; set; }

    public int? PatientPdId { get; set; }

    public string InsuranceCompany { get; set; } = null!;

    public DateOnly InsuranceValidity { get; set; }

    public string? Ward { get; set; }

    public bool? Discharged { get; set; }

    public virtual ICollection<MedicalHistory> MedicalHistories { get; set; } = new List<MedicalHistory>();

    public virtual PatientPersonalDatum? PatientPd { get; set; }
}
