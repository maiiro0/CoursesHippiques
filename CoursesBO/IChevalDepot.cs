// Définit les opérations sur les chevaux, dont le filtre par entraîneur.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    // Nom pas au hasard -> I = Interface ; Cheval = Liste des valeurs proposées par le formulaire ; Depot = code chargé de récupérer les données. 
    // Ici le dépot définit les opérations sur les chevaux
    public interface IChevalDepot
    {
        List<LigneCheval> Lister();
        List<LigneCheval> ListerParEntraineur(int idEntraineur);
        Cheval Lire(int id);
        int Ajouter(Cheval cheval);
        void Modifier(Cheval cheval);
        void Supprimer(int id);
    }
}