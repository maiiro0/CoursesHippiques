// Transmet le pseudo et le mot de passe et affiche les erreurs.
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
            // Program fournit le service qui travaille avec la session de ce lancement.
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
                    // OK ferme la fenêtre de connexion et autorise Program à afficher le menu.
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    // Un pseudo inconnu et un mot de passe erroné donnent le même message.
                    // La fenêtre reste ouverte pour permettre un autre essai.
                    lblErreur.Text = "Identifiant ou mot de passe incorrect.";
                }
            }
            catch (SqlException)
            {
                lblErreur.Text = "Impossible d'accéder à la base.";
            }
            finally
            {
                // Même en cas d'erreur SQL, on efface la saisie du mot de passe.
                txtMotDePasse.Clear();
            }
        }
    }
}
