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

        // Renvoie l'identifiant attribué par la base.
        int Ajouter(Course course);

        void Modifier(Course course);
        void Supprimer(int id);
    }
}
