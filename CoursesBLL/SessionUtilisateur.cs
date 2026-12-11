// Conserve l’identifiant du compte pendant la session.
using System;

namespace CoursesBLL
{
    public class SessionUtilisateur
    {
        // int? permet de représenter les deux états : l'identifiant du compte connecté, ou null.
        public int? IdUtilisateur { get; private set; }

        internal void Ouvrir(int id)
        {
            IdUtilisateur = id;
        }

        internal void Fermer()
        {
            IdUtilisateur = null;
        }

        // Un appelant qui exige un utilisateur connecté reçoit une exception si la session est fermée.
        public void ExigerConnexion()
        {
            if (IdUtilisateur == null)
            {
                throw new InvalidOperationException("Veuillez vous connecter.");
            }
        }
    }
}