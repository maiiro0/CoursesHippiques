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
        private int id;
        private string nom;
        private string prenom;
        private string localisation;
        private int nbChevaux;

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

        public string Prenom
        {
            get { return prenom; }
            set { prenom = value; }
        }

        public string Localisation
        {
            get { return localisation; }
            set { localisation = value; }
        }

        public int NbChevaux
        {
            get { return nbChevaux; }
            set { nbChevaux = value; }
        }
    }
}
