// Décrit le cheval, ses parents et ses liens avec les autres tables.
using System;

namespace CoursesBO
{
    public class Cheval
    {
        // Les champs sont privés. Le dépôt et le formulaire passent par les propriétés publiques.
        private int id;
        private string nom;
        private DateTime naissance;
        private bool estMale;
        private string pere;
        private string mere;

        // Couleur et spécialité restent des identifiants de la table cheval.
        private int idCouleur;
        private int idSpecialite;

        // La fiche du cheval contient les deux personnes associées.
        private Proprietaire proprietaire;
        private Entraineur entraineur;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }

        public DateTime Naissance
        {
            get { return naissance; }
            set { naissance = value; }
        }

        public bool EstMale
        {
            get { return estMale; }
            set { estMale = value; }
        }

        public string Pere
        {
            get { return pere; }
            set { pere = value; }
        }

        public string Mere
        {
            get { return mere; }
            set { mere = value; }
        }

        public int IdCouleur
        {
            get { return idCouleur; }
            set { idCouleur = value; }
        }

        public int IdSpecialite
        {
            get { return idSpecialite; }
            set { idSpecialite = value; }
        }

        public Proprietaire Proprietaire
        {
            get { return proprietaire; }
            set { proprietaire = value; }
        }

        public Entraineur Entraineur
        {
            get { return entraineur; }
            set { entraineur = value; }
        }
    }
}
