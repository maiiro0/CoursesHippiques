using System;
using System.Data.SqlClient;

namespace CoursesDAL
{
    public sealed class ConnexionSql
    {
        private readonly string chaine;

        public ConnexionSql(string chaine)
        {
            this.chaine = chaine;
        }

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
