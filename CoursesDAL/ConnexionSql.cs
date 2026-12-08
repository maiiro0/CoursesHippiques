using System;
using System.Data.SqlClient;

namespace CoursesDAL
{
    /// = classe responsable de créer et gérer les objets SqlConnection
    public sealed class ConnexionSql
    {
        private readonly string chaine;
        /// Constructeur : reçoit la chaîne de connexion et la stocke
        public ConnexionSql(string chaine)
        {
            this.chaine = chaine;
        }

        /// RETOUR : Une SqlConnection ouverte et prête à être utilisée
        public SqlConnection Ouvrir()
        {
            var cn = new SqlConnection(chaine);

            try
            {
                cn.Open();
                return cn;
            }
            catch
            {
                cn.Dispose();
                throw;
            }
        }
    }
}
