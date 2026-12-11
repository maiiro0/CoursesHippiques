// Regroupe l’identifiant et le mot de passe du compte à vérifier.
namespace CoursesBO
{
    // Le dépôt remplit ces deux champs pour que le service puisse vérifier le mot de passe
    // puis ouvrir la session avec l'identifiant du compte.
    public sealed class Compte
    {
        private int id;
        private string motDePasse;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string MotDePasse
        {
            get { return motDePasse; }
            set { motDePasse = value; }
        }
    }
}
