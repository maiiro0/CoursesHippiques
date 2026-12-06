using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    public sealed class Compte
    {
        public int Id { get; set; }
        // Ici, byte[] Sel = Sel est un tableau d'octet
        // SQLServer reçoit ces valeurs en varbinary, utiliser byte évite donc les conversions 
        public byte[] Sel { get; set; }
        public byte[] Empreinte { get; set; }
        public int Iterations { get; set; }
    }
}