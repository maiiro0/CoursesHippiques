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
            btnDeconnexion.Click += Deconnecter;
        }

        private void Deconnecter(object sender, EventArgs e)
        {
            ReconnexionDemandee = true;
            Close();
        }
    }
}
