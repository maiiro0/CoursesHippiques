// Recherche un compte en base à partir du pseudo saisi.
using System.Data.SqlClient;
using CoursesBO;

namespace CoursesDAL
{
    public sealed class CompteDepotSql : ICompteDepot
    {
        private readonly ConnexionSql connexion;

        public CompteDepotSql(ConnexionSql connexion)
        {
            this.connexion = connexion;
        }

        public Compte LireParPseudo(string pseudo)
        {
            string sql = @"
                   SELECT id_utilisateur, mdp_utilisateur
                   FROM dbo.utilisateur
                   WHERE pseudo_utilisateur = @pseudo";

            // Les using ferment le lecteur et la connexion, même si on quitte la méthode par return.
            using (var connexionOuverte = connexion.Ouvrir())
            using (var commande = new SqlCommand(sql, connexionOuverte))
            {
                // Le pseudo est transmis comme valeur du paramètre @pseudo, séparément du texte SQL.
                commande.Parameters.AddWithValue("@pseudo", pseudo);

                using (var lecteur = commande.ExecuteReader())
                {
                    if (lecteur.Read() == false)
                    {
                        return null;
                    }

                    // La requête lit les données du compte. Le service décide ensuite si la session peut s'ouvrir.
                    var compte = new Compte();
                    compte.Id = (int)lecteur["id_utilisateur"];
                    compte.MotDePasse = (string)lecteur["mdp_utilisateur"];

                    return compte;
                }
            }
        }
    }
}
