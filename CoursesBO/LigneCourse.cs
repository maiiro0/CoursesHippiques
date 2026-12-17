// Fournit les données d'une ligne du tableau avec le nom de l'hippodrome.
using System;
using System.Collections.Generic;

namespace CoursesBO
{
    public class LigneCourse
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int NbChevaux { get; set; }
        public string Nom { get; set; }
        public string Sexe { get; set; }
        public int? AgeMin { get; set; }
        public int? AgeMax { get; set; }
        public int PremiereAllocation { get; set; }
        public int DeuxiemeAllocation { get; set; }
        public int TroisiemeAllocation { get; set; }
        public int QuatriemeAllocation { get; set; }
        public int CinquiemeAllocation { get; set; }
        public string Hyppodrome { get; set; }
    }
}
