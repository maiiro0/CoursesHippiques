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
                   SELECT id_utilisateur, sel, empreinte, iterations
                   FROM dbo.utilisateur
                   WHERE pseudo_utilisateur = @pseudo";

            // on ouvre la connexion à la BDD
            using (var connexionOuverte = connexion.Ouvrir())
            // on prépare la commande avec en paramètre la requête + la connexion à la BDD
            using (var commande = new SqlCommand(sql, connexionOuverte))
            {
                commande.Parameters.AddWithValue("@pseudo", pseudo);

                using (var lecteur = commande.ExecuteReader())
                {
                    if (lecteur.Read() == false)
                    {
                        return null;
                    }

                    var compte = new Compte();
                    compte.Id = (int)lecteur["id_utilisateur"];
                    compte.Sel = (byte[])lecteur["sel"];
                    compte.Empreinte = (byte[])lecteur["empreinte"];
                    compte.Iterations = (int)lecteur["iterations"];

                    return compte;
                }
            }
        }
    }
}
