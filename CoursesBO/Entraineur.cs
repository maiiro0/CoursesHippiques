// Rassemble l’identité, la date de naissance et la localisation.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    /// Cette classe est utilisée par :
    /// - EntraineurDepot (DAL) : pour lire/écrire dans la base de données
    /// - Formulaires (GUI) : pour afficher et saisir les données
    public class Entraineur
    {
        private int id;
        private string nom;
        private string prenom;
        private string localisation;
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

        public string Localisation
        {
            get { return localisation; }
            set { localisation = value; }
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
