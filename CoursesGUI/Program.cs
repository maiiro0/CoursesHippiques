using System;
using System.Configuration;
using System.Windows.Forms;
using CoursesBLL;
using CoursesDAL;

namespace CoursesGUI
{
    internal static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var config = ConfigurationManager.ConnectionStrings["Courses"];
            if (config == null)
            {
                MessageBox.Show("Ajoute la connexion Courses dans App.config.");
                return;
            }

            var connexion = new ConnexionSql(config.ConnectionString);
            var depot = new CompteDepotSql(connexion);
            var session = new SessionUtilisateur();
            var service = new AuthentificationService(depot, session);

            bool revenir = true;
            while (revenir)
            {
                using (var formulaire = new FrmConnexion(service))
                {
                    // La connexion doit réussir avant d'ouvrir le menu et de donner accès aux entraîneurs.
                    if (formulaire.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }

                using (var menu = new Form1())
                {
                    menu.ShowDialog();
                    // Le bouton Déconnexion ramène à la connexion. La croix du menu quitte l'application.
                    revenir = menu.ReconnexionDemandee;
                }

                service.Deconnecter();
            }
        }
    }
}
