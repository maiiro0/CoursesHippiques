// Place les champs de connexion, le bouton et le message d’erreur.
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CoursesGUI
{
    partial class FrmConnexion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;
        private Label lblPseudo;
        private TextBox txtPseudo;
        private Label lblMotDePasse;
        private TextBox txtMotDePasse;
        private Button btnConnexion;
        private Label lblErreur;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblPseudo = new Label();
            this.txtPseudo = new TextBox();
            this.lblMotDePasse = new Label();
            this.txtMotDePasse = new TextBox();
            this.btnConnexion = new Button();
            this.lblErreur = new Label();
            this.SuspendLayout();

            this.lblPseudo.AutoSize = true;
            this.lblPseudo.Location = new Point(20, 20);
            this.lblPseudo.Name = "lblPseudo";
            this.lblPseudo.Text = "Pseudo";

            this.txtPseudo.Location = new Point(20, 40);
            this.txtPseudo.Name = "txtPseudo";
            this.txtPseudo.Size = new Size(300, 20);
            this.txtPseudo.TabIndex = 0;

            this.lblMotDePasse.AutoSize = true;
            this.lblMotDePasse.Location = new Point(20, 78);
            this.lblMotDePasse.Name = "lblMotDePasse";
            this.lblMotDePasse.Text = "Mot de passe";

            this.txtMotDePasse.Location = new Point(20, 98);
            this.txtMotDePasse.Name = "txtMotDePasse";
            this.txtMotDePasse.Size = new Size(300, 20);
            this.txtMotDePasse.TabIndex = 1;
            this.txtMotDePasse.UseSystemPasswordChar = true;

            // Le clic lance la vérification. Seul le code de FrmConnexion.cs peut ensuite renvoyer OK.
            this.btnConnexion.DialogResult = DialogResult.None;
            this.btnConnexion.Location = new Point(20, 140);
            this.btnConnexion.Name = "btnConnexion";
            this.btnConnexion.Size = new Size(100, 28);
            this.btnConnexion.TabIndex = 2;
            this.btnConnexion.Text = "Connexion";

            this.lblErreur.AutoSize = true;
            this.lblErreur.Location = new Point(20, 184);
            this.lblErreur.Name = "lblErreur";
            this.lblErreur.Text = "";

            this.AcceptButton = this.btnConnexion;
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(350, 220);
            this.Controls.Add(this.lblPseudo);
            this.Controls.Add(this.txtPseudo);
            this.Controls.Add(this.lblMotDePasse);
            this.Controls.Add(this.txtMotDePasse);
            this.Controls.Add(this.btnConnexion);
            this.Controls.Add(this.lblErreur);
            this.Text = "Connexion";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
