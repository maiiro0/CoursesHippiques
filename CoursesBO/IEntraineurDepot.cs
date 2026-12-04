using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    // Nom pas au hasard -> I = Interface ; Entraineur = Liste des valeurs proposées par le formulaire ; Depot = code chargé de récupérer les données. 
    // Ici le dépot définit les opérations sur les chevaux
    public interface IEntraineurDepot
    {
        List<LigneEntraineur> Lister();
        Entraineur Lire(int id);
        int Ajouter(Entraineur entraineur);
        void Modifier(Entraineur entraineur);
        void Supprimer(int id);
    }
}