// Dispose les champs du cheval et les quatre listes déroulantes.
namespace CoursesGUI
{
    partial class FrmAjoutChevaux
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblPere = new System.Windows.Forms.Label();
            this.txtPere = new System.Windows.Forms.TextBox();
            this.lblMere = new System.Windows.Forms.Label();
            this.txtMere = new System.Windows.Forms.TextBox();
            this.lblNaissance = new System.Windows.Forms.Label();
            this.dtpNaissance = new System.Windows.Forms.DateTimePicker();
            this.lblSexe = new System.Windows.Forms.Label();
            this.rdoMale = new System.Windows.Forms.RadioButton();
            this.rdoFemelle = new System.Windows.Forms.RadioButton();
            this.lblCouleur = new System.Windows.Forms.Label();
            this.cboCouleur = new System.Windows.Forms.ComboBox();
            this.lblSpecialite = new System.Windows.Forms.Label();
            this.cboSpecialite = new System.Windows.Forms.ComboBox();
            this.lblProprietaire = new System.Windows.Forms.Label();
            this.cboProprietaire = new System.Windows.Forms.ComboBox();
            this.lblEntraineur = new System.Windows.Forms.Label();
            this.cboEntraineur = new System.Windows.Forms.ComboBox();
            this.btnValider = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblAgeValeur = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // btnValider
            this.btnValider.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnValider.Location = new System.Drawing.Point(430, 12);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(80, 25);
            this.btnValider.TabIndex = 12;
            this.btnValider.Text = "Valider";
            this.btnValider.UseVisualStyleBackColor = true;
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);

            // btnAnnuler
            this.btnAnnuler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAnnuler.Location = new System.Drawing.Point(520, 12);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(80, 25);
            this.btnAnnuler.TabIndex = 13;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);

            // lblNom
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(20, 58);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(35, 13);
            this.lblNom.TabIndex = 20;
            this.lblNom.Text = "Nom :";

            // txtNom
            this.txtNom.Location = new System.Drawing.Point(100, 55);
            this.txtNom.MaxLength = 50;
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(200, 20);
            this.txtNom.TabIndex = 0;

            // lblPere
            this.lblPere.AutoSize = true;
            this.lblPere.Location = new System.Drawing.Point(20, 98);
            this.lblPere.Name = "lblPere";
            this.lblPere.Size = new System.Drawing.Size(35, 13);
            this.lblPere.TabIndex = 21;
            this.lblPere.Text = "Père :";

            // txtPere
            this.txtPere.Location = new System.Drawing.Point(100, 95);
            this.txtPere.MaxLength = 50;
            this.txtPere.Name = "txtPere";
            this.txtPere.Size = new System.Drawing.Size(200, 20);
            this.txtPere.TabIndex = 1;

            // lblMere
            this.lblMere.AutoSize = true;
            this.lblMere.Location = new System.Drawing.Point(20, 138);
            this.lblMere.Name = "lblMere";
            this.lblMere.Size = new System.Drawing.Size(37, 13);
            this.lblMere.TabIndex = 22;
            this.lblMere.Text = "Mère :";

            // txtMere
            this.txtMere.Location = new System.Drawing.Point(100, 135);
            this.txtMere.MaxLength = 50;
            this.txtMere.Name = "txtMere";
            this.txtMere.Size = new System.Drawing.Size(200, 20);
            this.txtMere.TabIndex = 2;

            // lblNaissance
            this.lblNaissance.AutoSize = true;
            this.lblNaissance.Location = new System.Drawing.Point(20, 178);
            this.lblNaissance.Name = "lblNaissance";
            this.lblNaissance.Size = new System.Drawing.Size(61, 13);
            this.lblNaissance.TabIndex = 23;
            this.lblNaissance.Text = "Naissance :";

            // dtpNaissance
            this.dtpNaissance.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNaissance.Location = new System.Drawing.Point(100, 175);
            this.dtpNaissance.Name = "dtpNaissance";
            this.dtpNaissance.Size = new System.Drawing.Size(200, 20);
            this.dtpNaissance.TabIndex = 3;

            // lblSexe
            this.lblSexe.AutoSize = true;
            this.lblSexe.Location = new System.Drawing.Point(20, 218);
            this.lblSexe.Name = "lblSexe";
            this.lblSexe.Size = new System.Drawing.Size(36, 13);
            this.lblSexe.TabIndex = 24;
            this.lblSexe.Text = "Sexe :";

            // rdoMale
            this.rdoMale.AutoSize = true;
            this.rdoMale.Location = new System.Drawing.Point(100, 216);
            this.rdoMale.Name = "rdoMale";
            this.rdoMale.Size = new System.Drawing.Size(48, 17);
            this.rdoMale.TabIndex = 4;
            this.rdoMale.TabStop = true;
            this.rdoMale.Text = "Mâle";
            this.rdoMale.UseVisualStyleBackColor = true;

            // rdoFemelle
            this.rdoFemelle.AutoSize = true;
            this.rdoFemelle.Location = new System.Drawing.Point(170, 216);
            this.rdoFemelle.Name = "rdoFemelle";
            this.rdoFemelle.Size = new System.Drawing.Size(62, 17);
            this.rdoFemelle.TabIndex = 5;
            this.rdoFemelle.Text = "Femelle";
            this.rdoFemelle.UseVisualStyleBackColor = true;

            // lblCouleur
            this.lblCouleur.AutoSize = true;
            this.lblCouleur.Location = new System.Drawing.Point(340, 58);
            this.lblCouleur.Name = "lblCouleur";
            this.lblCouleur.Size = new System.Drawing.Size(49, 13);
            this.lblCouleur.TabIndex = 25;
            this.lblCouleur.Text = "Couleur :";

            // cboCouleur
            this.cboCouleur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCouleur.FormattingEnabled = true;
            this.cboCouleur.Location = new System.Drawing.Point(420, 55);
            this.cboCouleur.Name = "cboCouleur";
            this.cboCouleur.Size = new System.Drawing.Size(180, 21);
            this.cboCouleur.TabIndex = 6;

            // lblSpecialite
            this.lblSpecialite.AutoSize = true;
            this.lblSpecialite.Location = new System.Drawing.Point(340, 98);
            this.lblSpecialite.Name = "lblSpecialite";
            this.lblSpecialite.Size = new System.Drawing.Size(58, 13);
            this.lblSpecialite.TabIndex = 26;
            this.lblSpecialite.Text = "Spécialité :";

            // cboSpecialite
            this.cboSpecialite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSpecialite.FormattingEnabled = true;
            this.cboSpecialite.Location = new System.Drawing.Point(420, 95);
            this.cboSpecialite.Name = "cboSpecialite";
            this.cboSpecialite.Size = new System.Drawing.Size(180, 21);
            this.cboSpecialite.TabIndex = 7;

            // lblProprietaire
            this.lblProprietaire.AutoSize = true;
            this.lblProprietaire.Location = new System.Drawing.Point(340, 138);
            this.lblProprietaire.Name = "lblProprietaire";
            this.lblProprietaire.Size = new System.Drawing.Size(67, 13);
            this.lblProprietaire.TabIndex = 27;
            this.lblProprietaire.Text = "Propriétaire :";

            // cboProprietaire
            this.cboProprietaire.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProprietaire.FormattingEnabled = true;
            this.cboProprietaire.Location = new System.Drawing.Point(420, 135);
            this.cboProprietaire.Name = "cboProprietaire";
            this.cboProprietaire.Size = new System.Drawing.Size(180, 21);
            this.cboProprietaire.TabIndex = 8;

            // lblEntraineur
            this.lblEntraineur.AutoSize = true;
            this.lblEntraineur.Location = new System.Drawing.Point(340, 178);
            this.lblEntraineur.Name = "lblEntraineur";
            this.lblEntraineur.Size = new System.Drawing.Size(60, 13);
            this.lblEntraineur.TabIndex = 28;
            this.lblEntraineur.Text = "Entraîneur :";

            // cboEntraineur
            this.cboEntraineur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEntraineur.FormattingEnabled = true;
            this.cboEntraineur.Location = new System.Drawing.Point(420, 175);
            this.cboEntraineur.Name = "cboEntraineur";
            this.cboEntraineur.Size = new System.Drawing.Size(180, 21);
            this.cboEntraineur.TabIndex = 9;

            // lblAge
            this.lblAge.AutoSize = true;
            this.lblAge.Location = new System.Drawing.Point(340, 218);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(32, 13);
            this.lblAge.TabIndex = 29;
            this.lblAge.Text = "Âge :";

            // lblAgeValeur (calculé, non modifiable)
            this.lblAgeValeur.AutoSize = true;
            this.lblAgeValeur.Location = new System.Drawing.Point(420, 218);
            this.lblAgeValeur.Name = "lblAgeValeur";
            this.lblAgeValeur.TabIndex = 30;

            // FrmAjoutChevaux
            this.AcceptButton = this.btnValider;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnAnnuler;
            this.ClientSize = new System.Drawing.Size(620, 260);
            this.Controls.Add(this.lblAgeValeur);
            this.Controls.Add(this.lblAge);
            this.Controls.Add(this.cboEntraineur);
            this.Controls.Add(this.lblEntraineur);
            this.Controls.Add(this.cboProprietaire);
            this.Controls.Add(this.lblProprietaire);
            this.Controls.Add(this.cboSpecialite);
            this.Controls.Add(this.lblSpecialite);
            this.Controls.Add(this.cboCouleur);
            this.Controls.Add(this.lblCouleur);
            this.Controls.Add(this.rdoFemelle);
            this.Controls.Add(this.rdoMale);
            this.Controls.Add(this.lblSexe);
            this.Controls.Add(this.dtpNaissance);
            this.Controls.Add(this.lblNaissance);
            this.Controls.Add(this.txtMere);
            this.Controls.Add(this.lblMere);
            this.Controls.Add(this.txtPere);
            this.Controls.Add(this.lblPere);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnValider);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAjoutChevaux";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Détails cheval";
            this.dtpNaissance.ValueChanged += new System.EventHandler(this.dtpNaissance_ValueChanged);
            this.Load += new System.EventHandler(this.FrmAjoutChevaux_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblPere;
        private System.Windows.Forms.TextBox txtPere;
        private System.Windows.Forms.Label lblMere;
        private System.Windows.Forms.TextBox txtMere;
        private System.Windows.Forms.Label lblNaissance;
        private System.Windows.Forms.DateTimePicker dtpNaissance;
        private System.Windows.Forms.Label lblSexe;
        private System.Windows.Forms.RadioButton rdoMale;
        private System.Windows.Forms.RadioButton rdoFemelle;
        private System.Windows.Forms.Label lblCouleur;
        private System.Windows.Forms.ComboBox cboCouleur;
        private System.Windows.Forms.Label lblSpecialite;
        private System.Windows.Forms.ComboBox cboSpecialite;
        private System.Windows.Forms.Label lblProprietaire;
        private System.Windows.Forms.ComboBox cboProprietaire;
        private System.Windows.Forms.Label lblEntraineur;
        private System.Windows.Forms.ComboBox cboEntraineur;
        private System.Windows.Forms.Button btnValider;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblAgeValeur;
    }
}