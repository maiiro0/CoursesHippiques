// Fournit les données d’une ligne du tableau, dont l’âge du cheval.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    public class LigneCheval
    {
            public int Id { get; set; }
            public string Nom { get; set; }
            public string Couleur { get; set; }
            public DateTime Naissance { get; set; }
            public string Specialite { get; set; }
            public string Entraineur { get; set; }
            public string Proprietaire { get; set; }
            public int Age => Ages.EnAnnees(Naissance, DateTime.Today); 
    }
}
