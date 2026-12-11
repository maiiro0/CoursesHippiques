// Regroupe l’identifiant et le mot de passe du compte à vérifier.
namespace CoursesBO
{
    // Le dépôt remplit ces deux champs pour que le service puisse vérifier le mot de passe
    // puis ouvrir la session avec l'identifiant du compte.
    public sealed class Compte
    {
        public int Id { get; set; }
        public string MotDePasse { get; set; }
    }
}
