using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using CoursesBLL;

namespace CoursesGUI
{
    public partial class FrmConnexion : Form
    {
        private readonly AuthentificationService service;

        public FrmConnexion(AuthentificationService service)
        {
            InitializeComponent();
            this.service = service;
            btnConnexion.Click += VerifierSaisie;
        }

        private void VerifierSaisie(object sender, EventArgs e)
        {
            lblErreur.Text = "";
            try
            {
                bool accepte = service.Connecter(
                    txtPseudo.Text, txtMotDePasse.Text);
                if (accepte)
                {
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    lblErreur.Text = "Identifiant ou mot de passe incorrect.";
                }
            }
            catch (SqlException)
            {
                lblErreur.Text = "Impossible d'accéder à la base.";
            }
            finally
            {
                txtMotDePasse.Clear();
            }
        }
    }
}
