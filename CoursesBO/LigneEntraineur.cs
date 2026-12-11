// Résume un entraîneur et son nombre de chevaux pour la liste.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    public class LigneEntraineur
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Localisation { get; set; }
        public int NbChevaux { get; set; }        
    }
}