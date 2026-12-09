using System;

namespace CoursesBO
{
    public class Cheval
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public DateTime Naissance { get; set; }
        public bool EstMale { get; set; }
        public string Pere { get; set; }
        public string Mere { get; set; }
        public int IdCouleur { get; set; }
        public int IdSpecialite { get; set; }
        public int IdProprietaire { get; set; }
        public int IdEntraineur { get; set; }
    }
}
