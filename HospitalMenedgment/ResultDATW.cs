using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalMenedgment
{
    public class ResultDATW
    {      
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public DateOnly WorkDate { get; set; }
        public byte StartTime { get; set; }
        public byte EndTime { get; set; }
        public int Totalhours { get; set; }
    }
}
