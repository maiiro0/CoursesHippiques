namespace CoursesGUI
{
    partial class FrmAjoutChevaux
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            this.lblSexe = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblNom = new System.Windows.Forms.Label();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnValider = new System.Windows.Forms.Button();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.lblNaissance = new System.Windows.Forms.Label();
            this.SelectSexe = new System.Windows.Forms.ComboBox();
            this.SelectPere = new System.Windows.Forms.ComboBox();
            this.lblPere = new System.Windows.Forms.Label();
            this.SelectMere = new System.Windows.Forms.ComboBox();
            this.lblMere = new System.Windows.Forms.Label();
            this.SelectCouleur = new System.Windows.Forms.ComboBox();
            this.lblCouleur = new System.Windows.Forms.Label();
            this.SelectSpecialite = new System.Windows.Forms.ComboBox();
            this.lblSpecialite = new System.Windows.Forms.Label();
            this.SelectProprietaire = new System.Windows.Forms.ComboBox();
            this.lblProprietaire = new System.Windows.Forms.Label();
            this.SelectEntraineur = new System.Windows.Forms.ComboBox();
            this.lblEntraineur = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblSexe
            // 
            this.lblSexe.AutoSize = true;
            this.lblSexe.Location = new System.Drawing.Point(82, 453);
            this.lblSexe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSexe.Name = "lblSexe";
            this.lblSexe.Size = new System.Drawing.Size(44, 16);
            this.lblSexe.TabIndex = 38;
            this.lblSexe.Text = "Sexe :";
            // 
            // txtNom
            // 
            this.txtNom.Location = new System.Drawing.Point(181, 133);
            this.txtNom.Margin = new System.Windows.Forms.Padding(4);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(262, 22);
            this.txtNom.TabIndex = 26;
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(82, 133);
            this.lblNom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(42, 16);
            this.lblNom.TabIndex = 36;
            this.lblNom.Text = "Nom :";
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAnnuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAnnuler.Location = new System.Drawing.Point(781, 56);
            this.btnAnnuler.Margin = new System.Windows.Forms.Padding(4);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(107, 31);
            this.btnAnnuler.TabIndex = 34;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            // 
            // btnValider
            // 
            this.btnValider.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnValider.Location = new System.Drawing.Point(661, 56);
            this.btnValider.Margin = new System.Windows.Forms.Padding(4);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(107, 31);
            this.btnValider.TabIndex = 33;
            this.btnValider.Text = "Valider";
            this.btnValider.UseVisualStyleBackColor = true;
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.Location = new System.Drawing.Point(181, 191);
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.TabIndex = 40;
            // 
            // lblNaissance
            // 
            this.lblNaissance.AutoSize = true;
            this.lblNaissance.Location = new System.Drawing.Point(82, 191);
            this.lblNaissance.Name = "lblNaissance";
            this.lblNaissance.Size = new System.Drawing.Size(78, 16);
            this.lblNaissance.TabIndex = 41;
            this.lblNaissance.Text = "Naissance :";
            // 
            // SelectSexe
            // 
            this.SelectSexe.FormattingEnabled = true;
            this.SelectSexe.Location = new System.Drawing.Point(181, 453);
            this.SelectSexe.Name = "SelectSexe";
            this.SelectSexe.Size = new System.Drawing.Size(262, 24);
            this.SelectSexe.TabIndex = 43;
            // 
            // SelectPere
            // 
            this.SelectPere.FormattingEnabled = true;
            this.SelectPere.Location = new System.Drawing.Point(626, 133);
            this.SelectPere.Name = "SelectPere";
            this.SelectPere.Size = new System.Drawing.Size(262, 24);
            this.SelectPere.TabIndex = 45;
            // 
            // lblPere
            // 
            this.lblPere.AutoSize = true;
            this.lblPere.Location = new System.Drawing.Point(527, 133);
            this.lblPere.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPere.Name = "lblPere";
            this.lblPere.Size = new System.Drawing.Size(42, 16);
            this.lblPere.TabIndex = 44;
            this.lblPere.Text = "Pere :";
            // 
            // SelectMere
            // 
            this.SelectMere.FormattingEnabled = true;
            this.SelectMere.Location = new System.Drawing.Point(626, 191);
            this.SelectMere.Name = "SelectMere";
            this.SelectMere.Size = new System.Drawing.Size(262, 24);
            this.SelectMere.TabIndex = 47;
            // 
            // lblMere
            // 
            this.lblMere.AutoSize = true;
            this.lblMere.Location = new System.Drawing.Point(527, 191);
            this.lblMere.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMere.Name = "lblMere";
            this.lblMere.Size = new System.Drawing.Size(44, 16);
            this.lblMere.TabIndex = 46;
            this.lblMere.Text = "Mere :";
            // 
            // SelectCouleur
            // 
            this.SelectCouleur.FormattingEnabled = true;
            this.SelectCouleur.Location = new System.Drawing.Point(626, 250);
            this.SelectCouleur.Name = "SelectCouleur";
            this.SelectCouleur.Size = new System.Drawing.Size(262, 24);
            this.SelectCouleur.TabIndex = 49;
            // 
            // lblCouleur
            // 
            this.lblCouleur.AutoSize = true;
            this.lblCouleur.Location = new System.Drawing.Point(527, 250);
            this.lblCouleur.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCouleur.Name = "lblCouleur";
            this.lblCouleur.Size = new System.Drawing.Size(59, 16);
            this.lblCouleur.TabIndex = 48;
            this.lblCouleur.Text = "Couleur :";
            // 
            // SelectSpecialite
            // 
            this.SelectSpecialite.FormattingEnabled = true;
            this.SelectSpecialite.Location = new System.Drawing.Point(626, 310);
            this.SelectSpecialite.Name = "SelectSpecialite";
            this.SelectSpecialite.Size = new System.Drawing.Size(262, 24);
            this.SelectSpecialite.TabIndex = 51;
            // 
            // lblSpecialite
            // 
            this.lblSpecialite.AutoSize = true;
            this.lblSpecialite.Location = new System.Drawing.Point(527, 310);
            this.lblSpecialite.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSpecialite.Name = "lblSpecialite";
            this.lblSpecialite.Size = new System.Drawing.Size(73, 16);
            this.lblSpecialite.TabIndex = 50;
            this.lblSpecialite.Text = "Spécialité :";
            // 
            // SelectProprietaire
            // 
            this.SelectProprietaire.FormattingEnabled = true;
            this.SelectProprietaire.Location = new System.Drawing.Point(626, 382);
            this.SelectProprietaire.Name = "SelectProprietaire";
            this.SelectProprietaire.Size = new System.Drawing.Size(262, 24);
            this.SelectProprietaire.TabIndex = 53;
            // 
            // lblProprietaire
            // 
            this.lblProprietaire.AutoSize = true;
            this.lblProprietaire.Location = new System.Drawing.Point(527, 382);
            this.lblProprietaire.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProprietaire.Name = "lblProprietaire";
            this.lblProprietaire.Size = new System.Drawing.Size(83, 16);
            this.lblProprietaire.TabIndex = 52;
            this.lblProprietaire.Text = "Propriétaire :";
            // 
            // SelectEntraineur
            // 
            this.SelectEntraineur.FormattingEnabled = true;
            this.SelectEntraineur.Location = new System.Drawing.Point(626, 450);
            this.SelectEntraineur.Name = "SelectEntraineur";
            this.SelectEntraineur.Size = new System.Drawing.Size(262, 24);
            this.SelectEntraineur.TabIndex = 55;
            // 
            // lblEntraineur
            // 
            this.lblEntraineur.AutoSize = true;
            this.lblEntraineur.Location = new System.Drawing.Point(527, 450);
            this.lblEntraineur.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEntraineur.Name = "lblEntraineur";
            this.lblEntraineur.Size = new System.Drawing.Size(73, 16);
            this.lblEntraineur.TabIndex = 54;
            this.lblEntraineur.Text = "Entraineur :";
            // 
            // FrmAjoutChevaux
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 572);
            this.Controls.Add(this.SelectEntraineur);
            this.Controls.Add(this.lblEntraineur);
            this.Controls.Add(this.SelectProprietaire);
            this.Controls.Add(this.lblProprietaire);
            this.Controls.Add(this.SelectSpecialite);
            this.Controls.Add(this.lblSpecialite);
            this.Controls.Add(this.SelectCouleur);
            this.Controls.Add(this.lblCouleur);
            this.Controls.Add(this.SelectMere);
            this.Controls.Add(this.lblMere);
            this.Controls.Add(this.SelectPere);
            this.Controls.Add(this.lblPere);
            this.Controls.Add(this.SelectSexe);
            this.Controls.Add(this.lblNaissance);
            this.Controls.Add(this.monthCalendar1);
            this.Controls.Add(this.lblSexe);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnValider);
            this.Name = "FrmAjoutChevaux";
            this.Text = "FrmAjoutChevaux";
            this.Load += new System.EventHandler(this.FrmAjoutChevaux_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblSexe;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnValider;
        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private System.Windows.Forms.Label lblNaissance;
        private System.Windows.Forms.ComboBox SelectSexe;
        private System.Windows.Forms.ComboBox SelectPere;
        private System.Windows.Forms.Label lblPere;
        private System.Windows.Forms.ComboBox SelectMere;
        private System.Windows.Forms.Label lblMere;
        private System.Windows.Forms.ComboBox SelectCouleur;
        private System.Windows.Forms.Label lblCouleur;
        private System.Windows.Forms.ComboBox SelectSpecialite;
        private System.Windows.Forms.Label lblSpecialite;
        private System.Windows.Forms.ComboBox SelectProprietaire;
        private System.Windows.Forms.Label lblProprietaire;
        private System.Windows.Forms.ComboBox SelectEntraineur;
        private System.Windows.Forms.Label lblEntraineur;
    }
}