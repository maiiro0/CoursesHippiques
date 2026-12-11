// Décrit le cheval, ses parents et ses liens avec les autres tables.
using System;

namespace CoursesBO
{
    public class Cheval
    {
        private int Id { get; set; }
        private string Nom { get; set; }
        private DateTime Naissance { get; set; }
        private bool EstMale { get; set; }
        private string Pere { get; set; }
        private string Mere { get; set; }
        // Ces identifiants correspondent aux liens de la table cheval.
        // La grille présente les libellés et les noms au moyen d'un objet LigneCheval.
        private int IdCouleur { get; set; }
        private int IdSpecialite { get; set; }
        public Proprietaire IdProprietaire { get; set; }
        public Entraineur IdEntraineur { get; set; }
    }
}
