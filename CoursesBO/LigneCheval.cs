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
        private int id;
        private string nom;
        private string couleur;
        private DateTime naissance;
        private string specialite;
        private string entraineur;
        private string proprietaire;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }

        public string Couleur
        {
            get { return couleur; }
            set { couleur = value; }
        }

        public DateTime Naissance
        {
            get { return naissance; }
            set { naissance = value; }
        }

        public string Specialite
        {
            get { return specialite; }
            set { specialite = value; }
        }

        public string Entraineur
        {
            get { return entraineur; }
            set { entraineur = value; }
        }

        public string Proprietaire
        {
            get { return proprietaire; }
            set { proprietaire = value; }
        }

        // L'âge dépend de la date de naissance et se recalcule à chaque lecture.
        public int Age
        {
            get { return Ages.EnAnnees(Naissance, DateTime.Today); }
        }
    }
}
