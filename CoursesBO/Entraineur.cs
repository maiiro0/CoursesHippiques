using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    public class Entraineur
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Localisation { get; set; }
        public DateTime Naissance { get; set; }
        public string Civilite { get; set; }
    }
}