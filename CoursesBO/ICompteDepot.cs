// Définit la recherche d’un compte par pseudo.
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
        // Renvoie le compte correspondant, ou null si le pseudo est inconnu.
        Compte LireParPseudo(string pseudo);
    }
}