// Regroupe les méthodes du dépôt utilisées par GestionCourses.
using System.Collections.Generic;

namespace CoursesBO
{
    public interface ICourseDepot
    {
        // La liste affiche le nom de l'hippodrome.
        List<LigneCourse> Lister();

        // La fiche d'une seule course contient l'identifiant de l'hippodrome.
        Course Lire(int id);

        // TODO Ajout : déclarer ici int Ajouter(Course course), comme dans IChevalDepot.

        void Modifier(Course course);
        void Supprimer(int id);
    }
}
