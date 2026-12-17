// Ouvre les deux listes du menu et permet de se déconnecter.
using System;
using System.Windows.Forms;

namespace CoursesGUI
{
    public partial class Form1 : Form
    {
        // Program lit cette valeur après la fermeture du menu. Par défaut, la croix la laisse à false.
        private bool reconnexionDemandee;

        public bool ReconnexionDemandee
        {
            get { return reconnexionDemandee; }
            set { reconnexionDemandee = value; }
        }

        public Form1()
        {
            // Le Designer crée les boutons. On relie ensuite chaque clic à son action.
            InitializeComponent();
            btnCourses.Click += OuvrirCourses;
            btnEntraineurs.Click += OuvrirEntraineurs;
            btnChevaux.Click += OuvrirChevaux;
            btnDeconnexion.Click += Deconnecter;
        }

        private void OuvrirEntraineurs(object sender, EventArgs e)
        {
            using (var liste = new FrmEntraineurs())
            {
                // ShowDialog(this) garde le menu en attente pendant la consultation.
                // Fermer la liste rend la main au menu avec la même session.
                liste.ShowDialog(this);
            }
        }

        private void Deconnecter(object sender, EventArgs e)
        {
            ReconnexionDemandee = true;
            Close();
        }

        private void OuvrirChevaux(object sender, EventArgs e)
        {
            using (var liste = new FrmChevaux())
            {
                // ShowDialog(this) garde le menu en attente pendant la consultation.
                // Fermer la liste rend la main au menu avec la même session.
                liste.ShowDialog(this);
            }

        }

        private void OuvrirCourses(object sender, EventArgs e)
        {
            using (var liste = new FrmCourses())
            {
                // ShowDialog(this) garde le menu en attente pendant la consultation.
                // Fermer la liste rend la main au menu avec la même session.
                liste.ShowDialog(this);
            }

        }
    }
}
