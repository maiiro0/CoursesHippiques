using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    // L'authentification utilise cette interface pour chercher un compte par pseudo.
    public interface ICompteDepot
    {
        Compte LireParPseudo(string pseudo);
    }
}