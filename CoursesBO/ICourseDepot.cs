using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    public interface ICourseDepot
    {
            List<Course> Lister();
            Course Lire(int id);
            /*int Ajouter(Course course);
            void Modifier(Course course);*/
            void Supprimer(int id);
        
    }
}
