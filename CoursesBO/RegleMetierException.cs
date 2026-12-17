// Signale une règle non respectée et, si besoin, le champ à corriger.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    public class RegleMetierException : Exception
    {
        // Nom du champ à corriger, ou null si la règle concerne toute la fiche.
        private string champ;

        public string Champ
        {
            get { return champ; }
            set { champ = value; }
        }

        public RegleMetierException(string message, string champ = null, Exception interne = null)
            : base(message, interne)
        {
            Champ = champ;
        }
    }
}
