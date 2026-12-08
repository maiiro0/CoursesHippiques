using CoursesBO;

namespace CoursesBLL
{
    public class AuthentificationService
    {
        private readonly ICompteDepot depot;
        private readonly SessionUtilisateur session;

        public AuthentificationService(ICompteDepot depot, SessionUtilisateur session)
        {
            this.depot = depot;
            this.session = session;
        }

        public bool Connecter(string pseudo, string secret)
        {
            session.Fermer();

            if (string.IsNullOrWhiteSpace(pseudo) || string.IsNullOrEmpty(secret))
            {
                return false;
            }

            pseudo = pseudo.Trim();
            if (pseudo.Length > 50)
            {
                return false;
            }

            Compte compte = depot.LireParPseudo(pseudo);
            if (compte == null)
            {
                return false;
            }

            if (secret != compte.MotDePasse)
            {
                return false;
            }

            session.Ouvrir(compte.Id);
            return true;
        }

        public void Deconnecter()
        {
            session.Fermer();
        }
    }
}
