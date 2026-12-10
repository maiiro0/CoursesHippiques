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

            var cfg = ConfigurationManager.ConnectionStrings["Courses"];
            var db = new ConnexionSql(cfg.ConnectionString);
            GestionChevaux.Initialiser(new ChevalDepot(db), new ReferentielDepotSql(db));

            // « Courses » est le nom de l'entrée dans App.config. Elle indique où trouver la base.
            var config = ConfigurationManager.ConnectionStrings["Courses"];
            if (config == null)
            {
                MessageBox.Show("Ajoute la connexion Courses dans App.config.");
                return;
            }

            // CompteDepotSql lit le compte en base. Le service vérifie le mot de passe
            // et conserve l'identifiant de l'utilisateur dans la session si la connexion réussit.
            var connexion = new ConnexionSql(config.ConnectionString);
            var depot = new CompteDepotSql(connexion);
            var session = new SessionUtilisateur();
            var service = new AuthentificationService(depot, session);

            // Chaque passage dans la boucle commence sur l'écran de connexion.
            bool revenir = true;
            while (revenir)
            {
                using (var formulaire = new FrmConnexion(service))
                {
                    // FrmConnexion renvoie OK après validation. Fermer cette fenêtre avec la croix
                    // fait quitter Main ici, avant la création du menu.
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

                // À la fermeture du menu, on efface l'identifiant, même si l'application va quitter.
                service.Deconnecter();
            }
        }
    }
}
