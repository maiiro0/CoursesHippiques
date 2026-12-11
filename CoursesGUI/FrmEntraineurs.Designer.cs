// Définit les colonnes de la liste, dont le nombre de chevaux.
namespace CoursesGUI
{
    // Cette partie de FrmEntraineurs décrit la grille et relie ses boutons aux méthodes de FrmEntraineurs.cs.
    partial class FrmEntraineurs
    {
        /// Variable nécessaire au concepteur.
        private System.ComponentModel.IContainer components = null;

        /// Nettoyage des ressources utilisées.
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
            this.dgvEntraineurs = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrenom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLocalisation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNbChevaux = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEntraineurs)).BeginInit();
            this.SuspendLayout();

            // dgvEntraineurs
            this.dgvEntraineurs.AllowUserToAddRows = false;
            this.dgvEntraineurs.AllowUserToDeleteRows = false;
            this.dgvEntraineurs.AllowUserToResizeRows = false;
            this.dgvEntraineurs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvEntraineurs.AutoGenerateColumns = false;
            this.dgvEntraineurs.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvEntraineurs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEntraineurs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colNom,
            this.colPrenom,
            this.colLocalisation,
            this.colNbChevaux});
            this.dgvEntraineurs.Location = new System.Drawing.Point(20, 55);
            this.dgvEntraineurs.MultiSelect = false;
            this.dgvEntraineurs.Name = "dgvEntraineurs";
            this.dgvEntraineurs.ReadOnly = true;
            this.dgvEntraineurs.RowHeadersVisible = false;
            this.dgvEntraineurs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEntraineurs.Size = new System.Drawing.Size(520, 345);
            this.dgvEntraineurs.TabIndex = 3;

            // L'identifiant reste dans la ligne même si sa colonne est masquée.
            // Les actions Modifier et Supprimer peuvent ainsi distinguer deux homonymes.
            this.colId.DataPropertyName = "Id";
            this.colId.HeaderText = "Id";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Visible = false;

            // colNom
            this.colNom.DataPropertyName = "Nom";
            this.colNom.HeaderText = "Nom";
            this.colNom.Name = "colNom";
            this.colNom.ReadOnly = true;
            this.colNom.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;

            // colPrenom
            this.colPrenom.DataPropertyName = "Prenom";
            this.colPrenom.HeaderText = "Prénom";
            this.colPrenom.Name = "colPrenom";
            this.colPrenom.ReadOnly = true;
            this.colPrenom.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;

            // colLocalisation
            this.colLocalisation.DataPropertyName = "Localisation";
            this.colLocalisation.HeaderText = "Localisation";
            this.colLocalisation.Name = "colLocalisation";
            this.colLocalisation.ReadOnly = true;
            this.colLocalisation.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;

            // colNbChevaux
            this.colNbChevaux.DataPropertyName = "NbChevaux";
            this.colNbChevaux.HeaderText = "Nombre de chevaux entraînés";
            this.colNbChevaux.Name = "colNbChevaux";
            this.colNbChevaux.ReadOnly = true;
            this.colNbChevaux.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;

            // btnAjouter
            this.btnAjouter.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAjouter.Location = new System.Drawing.Point(275, 15);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(80, 25);
            this.btnAjouter.TabIndex = 0;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);

            // btnModifier
            this.btnModifier.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnModifier.Location = new System.Drawing.Point(365, 15);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(80, 25);
            this.btnModifier.TabIndex = 1;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.UseVisualStyleBackColor = true;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);

            // btnSupprimer
            this.btnSupprimer.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSupprimer.Location = new System.Drawing.Point(455, 15);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(80, 25);
            this.btnSupprimer.TabIndex = 2;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = true;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);

            // FrmEntraineurs
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 420);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.dgvEntraineurs);
            this.MinimumSize = new System.Drawing.Size(400, 250);
            this.Name = "FrmEntraineurs";
            this.Text = "Liste des entraîneurs";
            this.Load += new System.EventHandler(this.FrmEntraineurs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEntraineurs)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvEntraineurs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrenom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLocalisation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNbChevaux;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
    }
}
