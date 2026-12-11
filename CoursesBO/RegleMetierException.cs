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
        public string Champ { get; private set; }       // "Nom", "Pere"... ou null
        public RegleMetierException(string message, string champ = null, Exception interne = null)
            : base(message, interne) { Champ = champ; }
    }
}
