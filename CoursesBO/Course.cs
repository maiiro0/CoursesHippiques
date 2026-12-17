using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    public class Course
    {
        private int id_course { get; set; }
        private DateTime date_course { get; set; }
        private int nb_chevaux_autorises_course { get; set; }
        private string libelle_course { get; set; }
        private char sexe_condition_course { get; set; }
        private int age_min_condition_course { get; set; }
        private int age_max_condition_course { get; set; }
        private int premiere_allocation { get; set; }
        private int deuxieme_allocation { get; set; }
        private int troisieme_allocation { get; set; }
        private int quatrieme_allocation { get; set; }
        private int cinquieme_allocation { get; set; }
        private int id_hyppodrome{ get; set; }

    } 
}

