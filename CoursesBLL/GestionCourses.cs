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

        // La liste déroulante affiche les hippodromes enregistrés en base.
        public static List<Choix> Hippodromes()
        {
            return Referentiel().Hippodromes();
        }

        // Regroupe les vérifications pour CreerCourse et ModifierCourse
        private static void VerifierCourse(Course c)
        {
            if (string.IsNullOrWhiteSpace(c.Nom) || c.Nom.Length > 50)
                throw new RegleMetierException("Le libellé est obligatoire (50 caractères maximum).", "Nom");
            if (c.IdHyppodrome <= 0)
                throw new RegleMetierException("Choisissez un hippodrome.", "Hippodrome");
            if (c.NbChevaux <= 0)
                throw new RegleMetierException("La course doit accepter au moins un cheval.", "NbChevaux");

            // Une course peut être ouverte à tous, sans limite d'âge.
            if (c.AgeMin < 0 || c.AgeMax < 0)
                throw new RegleMetierException("Les âges ne peuvent pas être négatifs.");
            if (c.AgeMin > c.AgeMax)
                throw new RegleMetierException("L'âge minimum ne peut pas dépasser l'âge maximum.");
            if (c.PremiereAllocation < 0 || c.DeuxiemeAllocation < 0 || c.TroisiemeAllocation < 0
                || c.QuatriemeAllocation < 0 || c.CinquiemeAllocation < 0)
                throw new RegleMetierException("Les allocations ne peuvent pas être négatives.");
        }

        // Crée une nouvelle course après validation
        public static int CreerCourse(Course c)
        {
            VerifierCourse(c);
            return Courses().Ajouter(c);
        }

        // Modifie une course existante après validation
        public static void ModifierCourse(Course c)
        {
            VerifierCourse(c);
            Courses().Modifier(c);
        }

        // On transmet au dépôt l’identifiant de la course sélectionnée.
        public static void SupprimerCourse(int id)
        {
            Courses().Supprimer(id);
        }
        
    }
}
