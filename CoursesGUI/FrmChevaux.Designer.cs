// Crée la grille et les boutons Ajouter, Modifier et Supprimer.
namespace CoursesGUI
{
    partial class FrmChevaux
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
            this.btnSupprimerChevaux = new System.Windows.Forms.Button();
            this.btnModifierChevaux = new System.Windows.Forms.Button();
            this.btnAjouterChevaux = new System.Windows.Forms.Button();
            this.dgvChevaux = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChevaux)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSupprimerChevaux
            // 
            this.btnSupprimerChevaux.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSupprimerChevaux.Location = new System.Drawing.Point(643, 19);
            this.btnSupprimerChevaux.Margin = new System.Windows.Forms.Padding(4);
            this.btnSupprimerChevaux.Name = "btnSupprimerChevaux";
            this.btnSupprimerChevaux.Size = new System.Drawing.Size(107, 31);
            this.btnSupprimerChevaux.TabIndex = 6;
            this.btnSupprimerChevaux.Text = "Supprimer";
            this.btnSupprimerChevaux.UseVisualStyleBackColor = true;
            this.btnSupprimerChevaux.Click += new System.EventHandler(this.btnSupprimerCheval_Click);
            // 
            // btnModifierChevaux
            // 
            this.btnModifierChevaux.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModifierChevaux.Location = new System.Drawing.Point(523, 19);
            this.btnModifierChevaux.Margin = new System.Windows.Forms.Padding(4);
            this.btnModifierChevaux.Name = "btnModifierChevaux";
            this.btnModifierChevaux.Size = new System.Drawing.Size(107, 31);
            this.btnModifierChevaux.TabIndex = 5;
            this.btnModifierChevaux.Text = "Modifier";
            this.btnModifierChevaux.UseVisualStyleBackColor = true;
            this.btnModifierChevaux.Click += new System.EventHandler(this.btnModifierCheval_Click);
            // 
            // btnAjouterChevaux
            // 
            this.btnAjouterChevaux.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAjouterChevaux.Location = new System.Drawing.Point(403, 19);
            this.btnAjouterChevaux.Margin = new System.Windows.Forms.Padding(4);
            this.btnAjouterChevaux.Name = "btnAjouterChevaux";
            this.btnAjouterChevaux.Size = new System.Drawing.Size(107, 31);
            this.btnAjouterChevaux.TabIndex = 4;
            this.btnAjouterChevaux.Text = "Ajouter";
            this.btnAjouterChevaux.UseVisualStyleBackColor = true;
            this.btnAjouterChevaux.Click += new System.EventHandler(this.btnAjouterCheval_Click);
            // 
            // dgvChevaux
            // 
            this.dgvChevaux.AllowUserToAddRows = false;
            this.dgvChevaux.AllowUserToDeleteRows = false;
            this.dgvChevaux.AllowUserToResizeRows = false;
            this.dgvChevaux.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvChevaux.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvChevaux.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChevaux.Location = new System.Drawing.Point(64, 69);
            this.dgvChevaux.Margin = new System.Windows.Forms.Padding(4);
            this.dgvChevaux.MultiSelect = false;
            this.dgvChevaux.Name = "dgvChevaux";
            this.dgvChevaux.ReadOnly = true;
            this.dgvChevaux.RowHeadersVisible = false;
            this.dgvChevaux.RowHeadersWidth = 51;
            this.dgvChevaux.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChevaux.Size = new System.Drawing.Size(686, 346);
            this.dgvChevaux.TabIndex = 7;
            // 
            // FrmChevaux
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(799, 442);
            this.Controls.Add(this.btnSupprimerChevaux);
            this.Controls.Add(this.btnModifierChevaux);
            this.Controls.Add(this.btnAjouterChevaux);
            this.Controls.Add(this.dgvChevaux);
            this.Name = "FrmChevaux";
            this.Text = "Liste des chevaux";
            this.Load += new System.EventHandler(this.FrmChevaux_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChevaux)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSupprimerChevaux;
        private System.Windows.Forms.Button btnModifierChevaux;
        private System.Windows.Forms.Button btnAjouterChevaux;
        private System.Windows.Forms.DataGridView dgvChevaux;
    }
}