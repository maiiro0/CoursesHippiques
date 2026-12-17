// Appelle le dépôt des courses pour répondre aux demandes du formulaire.
using CoursesBO;
using System;
using System.Collections.Generic;

namespace CoursesBLL
{
    public class GestionCourses
    {
        private static GestionCourses uneGestionCourses; // objet BLL

        // Accesseur en lecture
        public static GestionCourses GetGestionCourses()
        {
            if (uneGestionCourses == null)
            {
                uneGestionCourses = new GestionCourses();
            }
            return uneGestionCourses;
        }


        private static ICourseDepot depotCourse;
        private static IReferentielDepot depotReferentiels;

        // Appelée une seule fois au démarrage (Program.cs) : on donne à la BLL les dépôts déjà construits.
        public static void Initialiser(ICourseDepot courses, IReferentielDepot referentiels)
        {
            depotCourse = courses;
            depotReferentiels = referentiels;
        }

        private static ICourseDepot Courses()
        {
            if (depotCourse == null)
                throw new InvalidOperationException("GestionCourses.Initialiser doit être appelée au démarrage (Program.cs).");
            return depotCourse;
        }

        private static IReferentielDepot Referentiel()
        {
            if (depotReferentiels == null)
                throw new InvalidOperationException("GestionCourses.Initialiser doit être appelée au démarrage (Program.cs).");
            return depotReferentiels;
        }

        // Le formulaire attend une LigneCourse par course à afficher.
        public static List<LigneCourse> GetCourses()
        {
            return Courses().Lister(); 
        }

        public static Course GetCourse(int id)
        {
            return Courses().Lire(id);
        }

        public static List<Choix> Hyppodrome()
        {
            return Referentiel().Specialites();
        }

        /*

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
        */
        // On transmet au dépôt l’identifiant de la course sélectionnée.
        public static void SupprimerCourse(int id)
        {
            Courses().Supprimer(id);
        }
        
    }
}
