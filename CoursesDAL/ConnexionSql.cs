// Ouvre une connexion à SQL Server à la demande d’un dépôt.
using System;
using System.Data.SqlClient;

namespace CoursesDAL
{
    // Les dépôts des comptes et des entraîneurs utilisent la même classe pour ouvrir une connexion SQL.
    public sealed class ConnexionSql
    {
        private readonly string chaine;

        public ConnexionSql(string chaine)
        {
            this.chaine = chaine;
        }

        public SqlConnection Ouvrir()
        {
            // Chaque appel crée sa propre connexion. Le dépôt qui la reçoit la ferme avec using ou Dispose.
            var cn = new SqlConnection(chaine);
            try
            {
                cn.Open();
                return cn;
            }
            catch
            {
                // Si Open échoue, le dépôt n'a encore rien reçu à fermer. On libère la connexion ici.
                cn.Dispose();
                throw;
            }
        }
    }
}
