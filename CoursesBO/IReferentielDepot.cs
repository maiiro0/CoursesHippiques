// Précise quelles listes de choix le dépôt doit fournir.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    // Nom pas au hasard -> I = Interface ; Referentiel = Liste des valeurs proposées par le formulaire ; Depot = code chargé de récupérer les données. 
    // L'interface permet ici d'aller chercher les données nécéssaire et de les donner sous la forme d'un choix
    public interface IReferentielDepot
    {
        List<Choix> Couleurs();
        List<Choix> Specialites();
        List<Choix> Proprietaires();
        List<Choix> Entraineurs();
        List<Choix> Jockeys();
        List<Choix> Hippodromes();
    }
}