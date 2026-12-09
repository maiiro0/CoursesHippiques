using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    public interface ICompteDepot
    {
        Compte LireParPseudo(string pseudo);
    }
}