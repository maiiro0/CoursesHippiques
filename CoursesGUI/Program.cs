// Initialise les services et ouvre le menu après une connexion réussie.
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

            // « Courses » est le nom de l'entrée dans App.config. Elle indique où trouver la base.
            // On la vérifie AVANT tout usage, sinon une configuration absente ferait planter le lancement.
            var config = ConfigurationManager.ConnectionStrings["Courses"];
            if (config == null || string.IsNullOrWhiteSpace(config.ConnectionString))
            {
                MessageBox.Show("Ajoute la connexion Courses dans App.config.");
                return;
            }

            // Une seule connexion partagée par les dépôts (comptes, chevaux, référentiels).
            var connexion = new ConnexionSql(config.ConnectionString);

            // CompteDepotSql lit le compte en base. Le service vérifie le mot de passe
            // et conserve l'identifiant de l'utilisateur dans la session si la connexion réussit.
            var depot = new CompteDepotSql(connexion);
            var session = new SessionUtilisateur();
            var service = new AuthentificationService(depot, session);

            // La BLL reçoit ses dépôts dès le démarrage, avant l'ouverture des listes.
            var referentiels = new ReferentielDepotSql(connexion);
            GestionChevaux.Initialiser(new ChevalDepot(connexion), referentiels);
            GestionCourses.Initialiser(new CourseDepot(connexion), referentiels);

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
