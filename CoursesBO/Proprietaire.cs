using System;

namespace CoursesBO
{
    public class Proprietaire
    {
        // L'identifiant est aussi celui de la personne dans individu.
        private int id;
        private string nom;
        private string prenom;
        private DateTime naissance;
        private string civilite;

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

        public DateTime Naissance
        {
            get { return naissance; }
            set { naissance = value; }
        }

        public string Civilite
        {
            get { return civilite; }
            set { civilite = value; }
        }
    }
}
