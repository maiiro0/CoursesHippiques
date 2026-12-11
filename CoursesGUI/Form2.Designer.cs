// Dispose les champs de l’entraîneur et la grille de ses chevaux.
namespace CoursesGUI
{
    partial class Form2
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

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle styleAge = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblPrenom = new System.Windows.Forms.Label();
            this.txtPrenom = new System.Windows.Forms.TextBox();
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.lblCivilite = new System.Windows.Forms.Label();
            this.rdoM = new System.Windows.Forms.RadioButton();
            this.rdoMme = new System.Windows.Forms.RadioButton();
            this.rdoMelle = new System.Windows.Forms.RadioButton();
            this.lblLocalisation = new System.Windows.Forms.Label();
            this.txtLocalisation = new System.Windows.Forms.TextBox();
            this.btnValider = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.grpChevaux = new System.Windows.Forms.GroupBox();
            this.dgvChevaux = new System.Windows.Forms.DataGridView();
            this.colChevalNom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChevalCouleur = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChevalAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChevalSpecialite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChevalProprietaire = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpChevaux.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChevaux)).BeginInit();
            this.SuspendLayout();

            // btnValider
            this.btnValider.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnValider.Location = new System.Drawing.Point(430, 12);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(80, 25);
            this.btnValider.TabIndex = 8;
            this.btnValider.Text = "Valider";
            this.btnValider.UseVisualStyleBackColor = true;
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);

            // btnAnnuler
            this.btnAnnuler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAnnuler.Location = new System.Drawing.Point(520, 12);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(80, 25);
            this.btnAnnuler.TabIndex = 9;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);

            // lblPrenom
            this.lblPrenom.AutoSize = true;
            this.lblPrenom.Location = new System.Drawing.Point(20, 58);
            this.lblPrenom.Name = "lblPrenom";
            this.lblPrenom.Size = new System.Drawing.Size(49, 13);
            this.lblPrenom.TabIndex = 20;
            this.lblPrenom.Text = "Prénom :";

            // txtPrenom
            this.txtPrenom.Location = new System.Drawing.Point(100, 55);
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.Size = new System.Drawing.Size(200, 20);
            this.txtPrenom.TabIndex = 0;

            // lblNom
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(340, 58);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(35, 13);
            this.lblNom.TabIndex = 21;
            this.lblNom.Text = "Nom :";

            // txtNom
            this.txtNom.Location = new System.Drawing.Point(400, 55);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(200, 20);
            this.txtNom.TabIndex = 1;

            // lblAge
            this.lblAge.AutoSize = true;
            this.lblAge.Location = new System.Drawing.Point(20, 98);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(32, 13);
            this.lblAge.TabIndex = 22;
            this.lblAge.Text = "Âge :";

            // txtAge
            this.txtAge.Location = new System.Drawing.Point(100, 95);
            this.txtAge.MaxLength = 3;
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(50, 20);
            this.txtAge.TabIndex = 2;

            // lblCivilite
            this.lblCivilite.AutoSize = true;
            this.lblCivilite.Location = new System.Drawing.Point(340, 98);
            this.lblCivilite.Name = "lblCivilite";
            this.lblCivilite.Size = new System.Drawing.Size(48, 13);
            this.lblCivilite.TabIndex = 23;
            this.lblCivilite.Text = "Civilité :";

            // rdoM
            this.rdoM.AutoSize = true;
            this.rdoM.Location = new System.Drawing.Point(400, 96);
            this.rdoM.Name = "rdoM";
            this.rdoM.Size = new System.Drawing.Size(40, 17);
            this.rdoM.TabIndex = 3;
            this.rdoM.TabStop = true;
            this.rdoM.Text = "M.";
            this.rdoM.UseVisualStyleBackColor = true;

            // rdoMme
            this.rdoMme.AutoSize = true;
            this.rdoMme.Location = new System.Drawing.Point(450, 96);
            this.rdoMme.Name = "rdoMme";
            this.rdoMme.Size = new System.Drawing.Size(48, 17);
            this.rdoMme.TabIndex = 4;
            this.rdoMme.Text = "Mme";
            this.rdoMme.UseVisualStyleBackColor = true;

            // rdoMelle
            this.rdoMelle.AutoSize = true;
            this.rdoMelle.Location = new System.Drawing.Point(510, 96);
            this.rdoMelle.Name = "rdoMelle";
            this.rdoMelle.Size = new System.Drawing.Size(51, 17);
            this.rdoMelle.TabIndex = 5;
            this.rdoMelle.Text = "Melle";
            this.rdoMelle.UseVisualStyleBackColor = true;

            // lblLocalisation
            this.lblLocalisation.AutoSize = true;
            this.lblLocalisation.Location = new System.Drawing.Point(20, 138);
            this.lblLocalisation.Name = "lblLocalisation";
            this.lblLocalisation.Size = new System.Drawing.Size(69, 13);
            this.lblLocalisation.TabIndex = 24;
            this.lblLocalisation.Text = "Localisation :";

            // txtLocalisation
            this.txtLocalisation.Location = new System.Drawing.Point(100, 135);
            this.txtLocalisation.Name = "txtLocalisation";
            this.txtLocalisation.Size = new System.Drawing.Size(200, 20);
            this.txtLocalisation.TabIndex = 6;

            // grpChevaux
            this.grpChevaux.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpChevaux.Controls.Add(this.dgvChevaux);
            this.grpChevaux.Location = new System.Drawing.Point(20, 180);
            this.grpChevaux.Name = "grpChevaux";
            this.grpChevaux.Size = new System.Drawing.Size(580, 260);
            this.grpChevaux.TabIndex = 7;
            this.grpChevaux.TabStop = false;
            this.grpChevaux.Text = "Liste des chevaux entraînés";

            // dgvChevaux
            this.dgvChevaux.AllowUserToAddRows = false;
            this.dgvChevaux.AllowUserToDeleteRows = false;
            this.dgvChevaux.AllowUserToResizeRows = false;
            this.dgvChevaux.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvChevaux.AutoGenerateColumns = false;
            this.dgvChevaux.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvChevaux.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChevaux.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colChevalNom,
            this.colChevalCouleur,
            this.colChevalAge,
            this.colChevalSpecialite,
            this.colChevalProprietaire});
            this.dgvChevaux.Location = new System.Drawing.Point(12, 22);
            this.dgvChevaux.MultiSelect = false;
            this.dgvChevaux.Name = "dgvChevaux";
            this.dgvChevaux.ReadOnly = true;
            this.dgvChevaux.RowHeadersVisible = false;
            this.dgvChevaux.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChevaux.Size = new System.Drawing.Size(556, 226);
            this.dgvChevaux.TabIndex = 0;
            this.dgvChevaux.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChevaux_CellDoubleClick);

            // colChevalNom
            this.colChevalNom.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colChevalNom.DataPropertyName = "Nom";
            this.colChevalNom.HeaderText = "Nom";
            this.colChevalNom.Name = "colChevalNom";
            this.colChevalNom.ReadOnly = true;

            // colChevalCouleur
            this.colChevalCouleur.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colChevalCouleur.DataPropertyName = "Couleur";
            this.colChevalCouleur.HeaderText = "Couleur";
            this.colChevalCouleur.Name = "colChevalCouleur";
            this.colChevalCouleur.ReadOnly = true;

            // colChevalAge
            this.colChevalAge.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colChevalAge.DataPropertyName = "Age";
            this.colChevalAge.HeaderText = "Âge";
            this.colChevalAge.Name = "colChevalAge";
            this.colChevalAge.ReadOnly = true;
            this.colChevalAge.DefaultCellStyle = styleAge;

            // colChevalSpecialite
            this.colChevalSpecialite.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colChevalSpecialite.DataPropertyName = "Specialite";
            this.colChevalSpecialite.HeaderText = "Spécialité";
            this.colChevalSpecialite.Name = "colChevalSpecialite";
            this.colChevalSpecialite.ReadOnly = true;

            // colChevalProprietaire
            this.colChevalProprietaire.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colChevalProprietaire.DataPropertyName = "Proprietaire";
            this.colChevalProprietaire.HeaderText = "Propriétaire";
            this.colChevalProprietaire.Name = "colChevalProprietaire";
            this.colChevalProprietaire.ReadOnly = true;

            // styleAge : affiche "9 ans"
            styleAge.Format = "0\" ans\"";

            // Form2
            this.AcceptButton = this.btnValider;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnAnnuler;
            this.ClientSize = new System.Drawing.Size(620, 460);
            this.Controls.Add(this.grpChevaux);
            this.Controls.Add(this.txtLocalisation);
            this.Controls.Add(this.lblLocalisation);
            this.Controls.Add(this.rdoMelle);
            this.Controls.Add(this.rdoMme);
            this.Controls.Add(this.rdoM);
            this.Controls.Add(this.lblCivilite);
            this.Controls.Add(this.txtAge);
            this.Controls.Add(this.lblAge);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.txtPrenom);
            this.Controls.Add(this.lblPrenom);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnValider);
            this.MinimumSize = new System.Drawing.Size(520, 400);
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Détails entraîneur";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.grpChevaux.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChevaux)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.Label lblCivilite;
        private System.Windows.Forms.RadioButton rdoM;
        private System.Windows.Forms.RadioButton rdoMme;
        private System.Windows.Forms.RadioButton rdoMelle;
        private System.Windows.Forms.Label lblLocalisation;
        private System.Windows.Forms.TextBox txtLocalisation;
        private System.Windows.Forms.Button btnValider;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.GroupBox grpChevaux;
        private System.Windows.Forms.DataGridView dgvChevaux;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChevalNom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChevalCouleur;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChevalAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChevalSpecialite;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChevalProprietaire;
    }
}
