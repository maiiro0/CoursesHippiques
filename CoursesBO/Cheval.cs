using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    public class Cheval
    {
        private int Id { get; set; }
        private int CourseId { get; set; }
        private int IdCouleur  { get; set; }
        private int IdSpecialite { get; set; }
        private int IdProprietaire { get; set; }
        private int IdEntraineur { get; set; }
        private string Nom { get; set; }
        private string Pere { get; set; }
        private string Mere { get; set; }
        private DateTime Naissance { get; set; }
        private bool EstMale { get; set; }
        
    }
    
    
}
