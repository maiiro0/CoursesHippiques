// Contrôle les fiches des chevaux et appelle les dépôts de données.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoursesBO;
using CoursesDAL;

namespace CoursesBLL
{
    public class GestionChevaux
    {
        private static GestionChevaux uneGestionChevaux; // objet BLL

        // Accesseur en lecture
        public static GestionChevaux GetGestionChevaux()
        {
            if (uneGestionChevaux == null)
            {
                uneGestionChevaux = new GestionChevaux();
            }
            return uneGestionChevaux;
        }


        private static IChevalDepot depotChevaux;
        private static IReferentielDepot depotReferentiels;

        // Appelée une seule fois au démarrage (Program.cs) : on donne à la BLL les dépôts déjà construits.
        public static void Initialiser(IChevalDepot chevaux, IReferentielDepot referentiels)
        {
            depotChevaux = chevaux;
            depotReferentiels = referentiels;
        }

        private static IChevalDepot Chevaux()
        {
            if (depotChevaux == null)
                throw new InvalidOperationException("GestionChevaux.Initialiser doit être appelée au démarrage (Program.cs).");
            return depotChevaux;
        }

        private static IReferentielDepot Referentiel()
        {
            if (depotReferentiels == null)
                throw new InvalidOperationException("GestionChevaux.Initialiser doit être appelée au démarrage (Program.cs).");
            return depotReferentiels;
        }

        // Méthode qui renvoit une List d'objets Utilisateur en faisant appel à la méthode GetUtilisateurs() de la DAL
        public static List<LigneCheval> GetChevaux()
        {
            return Chevaux().Lister(); ;
        }

        public static List<LigneCheval> GetChevauxParEntraineur(int idEntraineur)
        {
            return Chevaux().ListerParEntraineur(idEntraineur);
        }

        public static Cheval GetCheval(int id)
        {
            return Chevaux().Lire(id);
        }

        public static List<Choix> Couleurs()
        {
            return Referentiel().Couleurs();
        }
        public static List<Choix> Specialites()
        {
            return Referentiel().Specialites();
        }
        public static List<Choix> Proprietaires()
        {
            return Referentiel().Proprietaires();
        }
        public static List<Choix> Entraineurs()
        {
            return Referentiel().Entraineurs();
        }


        // Méthode qui renvoi l’objet Cheval en l'ajoutant à la
        // BD avec la méthode Ajouter de la DAL
        public static int CreerCheval(Cheval c)
        {
            string nom = (c.Nom ?? "").Trim();
            string pere = (c.Pere ?? "").Trim();
            string mere = (c.Mere ?? "").Trim();

            if (nom.Length == 0 || nom.Length > 50)
                throw new RegleMetierException("Le nom est obligatoire (50 caractères maximum).", "Nom");
            if (c.Naissance.Date > DateTime.Today)
                throw new RegleMetierException("La naissance ne peut pas être dans le futur.", "Naissance");
            if (pere.Length == 0 || pere.Length > 50)
                throw new RegleMetierException("Le nom du père est obligatoire (50 caractères maximum).", "Pere");
            if (mere.Length == 0 || mere.Length > 50)
                throw new RegleMetierException("Le nom de la mère est obligatoire (50 caractères maximum).", "Mere");
            if (c.IdCouleur <= 0) throw new RegleMetierException("Choisissez une couleur.", "Couleur");
            if (c.IdSpecialite <= 0) throw new RegleMetierException("Choisissez une spécialité.", "Specialite");
            if (c.IdProprietaire <= 0) throw new RegleMetierException("Choisissez un propriétaire.", "Proprietaire");
            if (c.IdEntraineur <= 0) throw new RegleMetierException("Choisissez un entraîneur.", "Entraineur");
            return Chevaux().Ajouter(c);
        }
        // Méthode qui modifie un cheval avec la méthode Modifier de la DAL
        public static void ModifierCheval(Cheval c)
        {
            string nom = (c.Nom ?? "").Trim();
            string pere = (c.Pere ?? "").Trim();
            string mere = (c.Mere ?? "").Trim();

            if (nom.Length == 0 || nom.Length > 50)
                throw new RegleMetierException("Le nom est obligatoire (50 caractères maximum).", "Nom");
            if (c.Naissance.Date > DateTime.Today)
                throw new RegleMetierException("La naissance ne peut pas être dans le futur.", "Naissance");
            if (pere.Length == 0 || pere.Length > 50)
                throw new RegleMetierException("Le nom du père est obligatoire (50 caractères maximum).", "Pere");
            if (mere.Length == 0 || mere.Length > 50)
                throw new RegleMetierException("Le nom de la mère est obligatoire (50 caractères maximum).", "Mere");
            if (c.IdCouleur <= 0) throw new RegleMetierException("Choisissez une couleur.", "Couleur");
            if (c.IdSpecialite <= 0) throw new RegleMetierException("Choisissez une spécialité.", "Specialite");
            if (c.IdProprietaire <= 0) throw new RegleMetierException("Choisissez un propriétaire.", "Proprietaire");
            if (c.IdEntraineur <= 0) throw new RegleMetierException("Choisissez un entraîneur.", "Entraineur");
            Chevaux().Modifier(c);
        }
        // Méthode qui supprime un Utilisateur avec la méthode DeleteUtilisateur de la DAL
        public static void SupprimerCheval(int id)
        {
            Chevaux().Supprimer(id);
        }
    }
}
