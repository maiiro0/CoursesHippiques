// Vérifie les identifiants et gère la connexion et la déconnexion.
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
            // On enlève toute session précédente avant l'essai. Un refus laisse ainsi la session fermée.
            session.Fermer();

            if (string.IsNullOrWhiteSpace(pseudo) || string.IsNullOrEmpty(secret))
            {
                return false;
            }

            pseudo = pseudo.Trim();
            // La colonne pseudo_utilisateur accepte 50 caractères. Une saisie plus longue est refusée ici.
            if (pseudo.Length > 50)
            {
                return false;
            }

            Compte compte = depot.LireParPseudo(pseudo);
            // Le dépôt renvoie null si aucun utilisateur ne porte ce pseudo.
            if (compte == null)
            {
                return false;
            }

            if (secret != compte.MotDePasse)
            {
                return false;
            }

            // Seul l'identifiant du compte est conservé dans la session après vérification du mot de passe.
            session.Ouvrir(compte.Id);
            return true;
        }

        public void Deconnecter()
        {
            session.Fermer();
        }
    }
}
