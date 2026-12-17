using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    public class LigneCourse
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int NbChevaux { get; set; }
        public string Nom { get; set; }
        public char Sexe { get; set; }
        public int AgeMin { get; set; }
        public int AgeMax { get; set; }
        public int PremiereAllocation { get; set; }
        public int DeuxiemeAllocation { get; set; }
        public int TroisiemeAllocation { get; set; }
        public int QuatriemeAllocation { get; set; }
        public int CinquiemeAllocation { get; set; }
        public string Hyppodrome { get; set; }
    }
}
