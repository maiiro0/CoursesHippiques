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
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Localisation { get; set; }
        public DateTime Naissance { get; set; }
        public string Civilite { get; set; }
    }
}
