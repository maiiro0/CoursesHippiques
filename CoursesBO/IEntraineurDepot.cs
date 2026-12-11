// Définit les opérations de gestion des entraîneurs.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    // Ici le dépot définit les opérations sur les chevaux
    public interface IEntraineurDepot
    {
        /// Lister() : récupère TOUS les entraîneurs avec le nombre de chevaux
        /// RETOUR : List<LigneEntraineur>
        /// = liste d'objets légers contenant Id, Nom, Prenom, Localisation, NbChevaux
        /// UTILISÉ POUR : afficher dans une DataGridView ou ComboBox
        List<LigneEntraineur> Lister();
        Entraineur Lire(int id);
        int Ajouter(Entraineur entraineur);
        void Modifier(Entraineur entraineur);
        void Supprimer(int id);
    }
}
