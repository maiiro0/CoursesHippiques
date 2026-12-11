// Décrit le cheval, ses parents et ses liens avec les autres tables.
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
        // Ces identifiants correspondent aux liens de la table cheval.
        // La grille présente les libellés et les noms au moyen d'un objet LigneCheval.
        public int IdCouleur { get; set; }
        public int IdSpecialite { get; set; }
        public int IdProprietaire { get; set; }
        public int IdEntraineur { get; set; }
    }
}
