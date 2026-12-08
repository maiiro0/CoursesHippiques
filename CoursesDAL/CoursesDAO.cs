using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoursesBO;
using System.Data.SqlClient;
using System.Configuration;

public class CoursesDAO
{
    private string connectionString;

    public CoursesDAO()
    {
        connectionString = ConfigurationManager.ConnectionStrings["CoursesHippiques"].ConnectionString;
    }

    public void VerifierParcoursCourses()
    {
        string chaineConnexion = ConfigurationManager.ConnectionStrings["CoursesHippiques"].ConnectionString;
        ConnexionBD.GetConnexionBD().SetchaineConnexion(chaineConnexion);
    }

    public void VerifierCompteurs()
    {
        ConnexionBD connexion = ConnexionBD.GetConnexionBD();
        SqlConnection sqlConn = connexion.GetSqlConnexion();

        string[] requetes = new string[]
        {
            "SELECT COUNT(*) AS Chevaux FROM dbo.cheval",
            "SELECT COUNT(*) AS Entraineurs FROM dbo.entraineur",
            "SELECT COUNT(*) AS Engagements FROM dbo.engager",
            "SELECT COUNT(*) AS Comptes FROM dbo.utilisateur"
        };

            try
            {
                SqlCommand commande = new SqlCommand(requete, sqlConn);
                sqlConn.Open();
                SqlDataReader lecteur = commande.ExecuteReader();

                if (lecteur.Read())
                {
                    string nomCheval = lecteur["nom_cheval"].ToString();
                    string entraineur = lecteur["Entraineur"].ToString();
                    string proprietaire = lecteur["Proprietaire"].ToString();

                    Console.WriteLine("Cheval: " + nomCheval);
                    Console.WriteLine("Entraîneur: " + entraineur);
                    Console.WriteLine("Propriétaire: " + proprietaire);
                }

                lecteur.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur: " + ex.Message);
            }
        }
    }
}
