namespace CoursesGUI
{
    partial class FrmCourses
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
            this.btnSupprimerCourses = new System.Windows.Forms.Button();
            this.btnModifierCourses = new System.Windows.Forms.Button();
            this.btnAjouterCourses = new System.Windows.Forms.Button();
            this.dgvCourses = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSupprimerCourses
            // 
            this.btnSupprimerCourses.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSupprimerCourses.Location = new System.Drawing.Point(636, 27);
            this.btnSupprimerCourses.Margin = new System.Windows.Forms.Padding(4);
            this.btnSupprimerCourses.Name = "btnSupprimerCourses";
            this.btnSupprimerCourses.Size = new System.Drawing.Size(107, 31);
            this.btnSupprimerCourses.TabIndex = 10;
            this.btnSupprimerCourses.Text = "Supprimer";
            this.btnSupprimerCourses.UseVisualStyleBackColor = true;
            // 
            // btnModifierCourses
            // 
            this.btnModifierCourses.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModifierCourses.Location = new System.Drawing.Point(516, 27);
            this.btnModifierCourses.Margin = new System.Windows.Forms.Padding(4);
            this.btnModifierCourses.Name = "btnModifierCourses";
            this.btnModifierCourses.Size = new System.Drawing.Size(107, 31);
            this.btnModifierCourses.TabIndex = 9;
            this.btnModifierCourses.Text = "Modifier";
            this.btnModifierCourses.UseVisualStyleBackColor = true;
            this.btnModifierCourses.Click += new System.EventHandler(this.btnModifierCourse_Click);
            // 
            // btnAjouterCourses
            // 
            this.btnAjouterCourses.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAjouterCourses.Location = new System.Drawing.Point(396, 27);
            this.btnAjouterCourses.Margin = new System.Windows.Forms.Padding(4);
            this.btnAjouterCourses.Name = "btnAjouterCourses";
            this.btnAjouterCourses.Size = new System.Drawing.Size(107, 31);
            this.btnAjouterCourses.TabIndex = 8;
            this.btnAjouterCourses.Text = "Ajouter";
            this.btnAjouterCourses.UseVisualStyleBackColor = true;
            this.btnAjouterCourses.Click += new System.EventHandler(this.btnAjouterCourse_Click);
            // 
            // dgvCourses
            // 
            this.dgvCourses.AllowUserToAddRows = false;
            this.dgvCourses.AllowUserToDeleteRows = false;
            this.dgvCourses.AllowUserToResizeRows = false;
            this.dgvCourses.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCourses.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCourses.Location = new System.Drawing.Point(57, 77);
            this.dgvCourses.Margin = new System.Windows.Forms.Padding(4);
            this.dgvCourses.MultiSelect = false;
            this.dgvCourses.Name = "dgvCourses";
            this.dgvCourses.ReadOnly = true;
            this.dgvCourses.RowHeadersVisible = false;
            this.dgvCourses.RowHeadersWidth = 51;
            this.dgvCourses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCourses.Size = new System.Drawing.Size(686, 346);
            this.dgvCourses.TabIndex = 11;
            // 
            // FrmCourses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSupprimerCourses);
            this.Controls.Add(this.btnModifierCourses);
            this.Controls.Add(this.btnAjouterCourses);
            this.Controls.Add(this.dgvCourses);
            this.Name = "FrmCourses";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Liste des courses";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSupprimerCourses;
        private System.Windows.Forms.Button btnModifierCourses;
        private System.Windows.Forms.Button btnAjouterCourses;
        private System.Windows.Forms.DataGridView dgvCourses;
    }
}