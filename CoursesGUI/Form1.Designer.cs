// Dispose les boutons Chevaux, Entraîneurs et Déconnexion.
namespace CoursesGUI
{
    // Les deux branches utilisaient le nom Form1 pour deux fenêtres différentes.
    // Form1 reste le menu. La grille et ses boutons sont regroupés dans FrmEntraineurs.
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnEntraineurs;
        private System.Windows.Forms.Button btnDeconnexion;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnEntraineurs = new System.Windows.Forms.Button();
            this.btnDeconnexion = new System.Windows.Forms.Button();
            this.btnChevaux = new System.Windows.Forms.Button();
            this.btnCourses = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnEntraineurs
            // 
            this.btnEntraineurs.Location = new System.Drawing.Point(146, 28);
            this.btnEntraineurs.Name = "btnEntraineurs";
            this.btnEntraineurs.Size = new System.Drawing.Size(120, 30);
            this.btnEntraineurs.TabIndex = 0;
            this.btnEntraineurs.Text = "Entraîneurs";
            // 
            // btnDeconnexion
            // 
            this.btnDeconnexion.Location = new System.Drawing.Point(398, 28);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(120, 30);
            this.btnDeconnexion.TabIndex = 1;
            this.btnDeconnexion.Text = "Déconnexion";
            // 
            // btnChevaux
            // 
            this.btnChevaux.Location = new System.Drawing.Point(272, 28);
            this.btnChevaux.Name = "btnChevaux";
            this.btnChevaux.Size = new System.Drawing.Size(120, 30);
            this.btnChevaux.TabIndex = 2;
            this.btnChevaux.Text = "Chevaux";
            // 
            // btnCourses
            // 
            this.btnCourses.Location = new System.Drawing.Point(26, 28);
            this.btnCourses.Name = "btnCourses";
            this.btnCourses.Size = new System.Drawing.Size(114, 30);
            this.btnCourses.TabIndex = 3;
            this.btnCourses.Text = "Courses";
            this.btnCourses.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(542, 81);
            this.Controls.Add(this.btnCourses);
            this.Controls.Add(this.btnChevaux);
            this.Controls.Add(this.btnEntraineurs);
            this.Controls.Add(this.btnDeconnexion);
            this.Name = "Form1";
            this.Text = "Menu principal";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnChevaux;
        private System.Windows.Forms.Button btnCourses;
    }
}
