using System;
using System.Windows.Forms;

namespace CoursesGUI
{
    public partial class Form1 : Form
    {
        public bool ReconnexionDemandee { get; private set; }

        public Form1()
        {
            InitializeComponent();
            btnEntraineurs.Click += OuvrirEntraineurs;
            btnDeconnexion.Click += Deconnecter;
        }

        private void OuvrirEntraineurs(object sender, EventArgs e)
        {
            using (var liste = new FrmEntraineurs())
            {
                // La liste s'ouvre dans sa propre fenêtre. À sa fermeture, on retrouve le menu avec la même session.
                liste.ShowDialog(this);
            }
        }

        private void Deconnecter(object sender, EventArgs e)
        {
            ReconnexionDemandee = true;
            Close();
        }
    }
}
