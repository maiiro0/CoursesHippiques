// Calcule l’âge en années complètes à partir de la date de naissance.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesBO
{
    public static class Ages
    {
        public static int EnAnnees(DateTime naissance, DateTime dateDeCalcul)
        {
            int ans = dateDeCalcul.Year - naissance.Year;

            if (naissance.Date.AddYears(ans) > dateDeCalcul.Date)
            {
                ans--;
            }

            return ans;
        }
    }
}