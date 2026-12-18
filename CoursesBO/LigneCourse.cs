// Fournit les données d'une ligne du tableau avec le nom de l'hippodrome.
using System;
using System.Collections.Generic;

namespace CoursesBO
{
    public class LigneCourse
    {
        private int id;
        private DateTime date;
        private int nbChevaux;
        private string nom;
        private string sexe;
        private int? ageMin;
        private int? ageMax;
        private int premiereAllocation;
        private int deuxiemeAllocation;
        private int troisiemeAllocation;
        private int quatriemeAllocation;
        private int cinquiemeAllocation;
        private string hyppodrome;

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

        public string Hyppodrome
        {
            get { return hyppodrome; }
            set { hyppodrome = value; }
        }
    }
}
