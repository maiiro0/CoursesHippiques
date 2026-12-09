using System;

namespace CoursesBLL
{
    public class SessionUtilisateur
    {
        // int? -> peut contenir un entier ou un null, selon que l'utilisateur est connecté ou pas
        public int? IdUtilisateur { get; private set; }

        internal void Ouvrir(int id)
        {
            IdUtilisateur = id;
        }

        internal void Fermer()
        {
            IdUtilisateur = null;
        }

        // renvoi une erreur si l'utilisateur n'est pas connecter
        public void ExigerConnexion()
        {
            if (IdUtilisateur == null)
            {
                throw new InvalidOperationException("Veuillez vous connecter.");
            }
        }
    }
}