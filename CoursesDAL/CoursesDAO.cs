// Compte les chevaux pour un test en console, hors du menu.
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using CoursesBO;

namespace CoursesDAL
{
    public class CoursesDAO
    {
        private ConnexionSql db;

        public CoursesDAO()
        {
            var cfg = ConfigurationManager.ConnectionStrings["Courses"];
            if (cfg == null)
                throw new Exception("Connexion 'Courses' non trouvée dans App.config");
            
            db = new ConnexionSql(cfg.ConnectionString);
        }

        public void VerifierCompteurs()
        {
            try
            {
                using (SqlConnection cn = db.Ouvrir())
                using (SqlCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) AS Total FROM dbo.cheval";
                    int nbChevaux = (int)cmd.ExecuteScalar();
                    Console.WriteLine("Chevaux: " + nbChevaux);
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Erreur: " + ex.Message);
            }
        }
    }
}
