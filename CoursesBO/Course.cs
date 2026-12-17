// Décrit une course, ses conditions de participation et ses allocations.
using System;

namespace CoursesBO
{
    public class Course
    {
        // Comme pour Cheval, le dépôt utilise les propriétés publiques.
        private int id;
        private DateTime date;
        private int nbChevaux;
        private string nom;
        // Une course peut ne pas imposer de sexe ni de limite d'âge.
        // Le ? permet de garder un âge vide quand la base renvoie NULL.
        private string sexe;
        private int? ageMin;
        private int? ageMax;

        // Montants versés aux cinq premiers de la course.
        private int premiereAllocation;
        private int deuxiemeAllocation;
        private int troisiemeAllocation;
        private int quatriemeAllocation;
        private int cinquiemeAllocation;

        // La fiche garde l'identifiant de l'hippodrome pour le lien avec la base.
        private int idHyppodrome;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }

        public int NbChevaux
        {
            get { return nbChevaux; }
            set { nbChevaux = value; }
        }

        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }

        public string Sexe
        {
            get { return sexe; }
            set { sexe = value; }
        }

        public int? AgeMin
        {
            get { return ageMin; }
            set { ageMin = value; }
        }

        public int? AgeMax
        {
            get { return ageMax; }
            set { ageMax = value; }
        }

        public int PremiereAllocation
        {
            get { return premiereAllocation; }
            set { premiereAllocation = value; }
        }

        public int DeuxiemeAllocation
        {
            get { return deuxiemeAllocation; }
            set { deuxiemeAllocation = value; }
        }

        public int TroisiemeAllocation
        {
            get { return troisiemeAllocation; }
            set { troisiemeAllocation = value; }
        }

        public int QuatriemeAllocation
        {
            get { return quatriemeAllocation; }
            set { quatriemeAllocation = value; }
        }

        public int CinquiemeAllocation
        {
            get { return cinquiemeAllocation; }
            set { cinquiemeAllocation = value; }
        }

        public int IdHyppodrome
        {
            get { return idHyppodrome; }
            set { idHyppodrome = value; }
        }
    }
}
