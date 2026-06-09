using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalMenedgment
{
    public class DoctorWorkHoursDto
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string Specialization { get; set; }
        public DateOnly WorkDate { get; set; }
        public int StartTime { get; set; }
        public int EndTime { get; set; }
        public int HoursWorked { get; set; }
        public int TotalHoursPerMonth { get; set; }
    }
}
