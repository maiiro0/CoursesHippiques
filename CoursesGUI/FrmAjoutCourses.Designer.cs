namespace CoursesGUI
{
    partial class FrmAjoutCourses
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblHippodrome = new System.Windows.Forms.Label();
            this.cboHippodrome = new System.Windows.Forms.ComboBox();
            this.lblChevaux = new System.Windows.Forms.Label();
            this.numChevaux = new System.Windows.Forms.NumericUpDown();
            this.lblConditions = new System.Windows.Forms.Label();
            this.lblSexe = new System.Windows.Forms.Label();
            this.cboSexe = new System.Windows.Forms.ComboBox();
            this.lblAgeMin = new System.Windows.Forms.Label();
            this.txtAgeMin = new System.Windows.Forms.TextBox();
            this.lblAgeMax = new System.Windows.Forms.Label();
            this.txtAgeMax = new System.Windows.Forms.TextBox();
            this.lblAllocations = new System.Windows.Forms.Label();
            this.lblPremier = new System.Windows.Forms.Label();
            this.numPremier = new System.Windows.Forms.NumericUpDown();
            this.lblDeuxieme = new System.Windows.Forms.Label();
            this.numDeuxieme = new System.Windows.Forms.NumericUpDown();
            this.lblTroisieme = new System.Windows.Forms.Label();
            this.numTroisieme = new System.Windows.Forms.NumericUpDown();
            this.lblQuatrieme = new System.Windows.Forms.Label();
            this.numQuatrieme = new System.Windows.Forms.NumericUpDown();
            this.lblCinquieme = new System.Windows.Forms.Label();
            this.numCinquieme = new System.Windows.Forms.NumericUpDown();
            this.btnValider = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numChevaux)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPremier)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDeuxieme)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTroisieme)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuatrieme)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCinquieme)).BeginInit();
            this.SuspendLayout();
            // lblNom
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(20, 24);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(110, 21);
            this.lblNom.TabIndex = 0;
            this.lblNom.Text = "Libellé";
            // txtNom
            this.txtNom.MaxLength = 50;
            this.txtNom.Location = new System.Drawing.Point(130, 20);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(280, 21);
            this.txtNom.TabIndex = 1;
            // lblDate
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(440, 24);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(50, 21);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "Date";
            // dtpDate
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(490, 20);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(125, 21);
            this.dtpDate.TabIndex = 3;
            // lblHippodrome
            this.lblHippodrome.AutoSize = true;
            this.lblHippodrome.Location = new System.Drawing.Point(20, 62);
            this.lblHippodrome.Name = "lblHippodrome";
            this.lblHippodrome.Size = new System.Drawing.Size(110, 21);
            this.lblHippodrome.TabIndex = 4;
            this.lblHippodrome.Text = "Hippodrome";
            // cboHippodrome
            this.cboHippodrome.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHippodrome.Location = new System.Drawing.Point(130, 58);
            this.cboHippodrome.Name = "cboHippodrome";
            this.cboHippodrome.Size = new System.Drawing.Size(280, 21);
            this.cboHippodrome.TabIndex = 5;
            // lblChevaux
            this.lblChevaux.AutoSize = true;
            this.lblChevaux.Location = new System.Drawing.Point(440, 62);
            this.lblChevaux.Name = "lblChevaux";
            this.lblChevaux.Size = new System.Drawing.Size(90, 21);
            this.lblChevaux.TabIndex = 6;
            this.lblChevaux.Text = "Chevaux max.";
            // numChevaux
            this.numChevaux.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.numChevaux.Location = new System.Drawing.Point(530, 58);
            this.numChevaux.Name = "numChevaux";
            this.numChevaux.Size = new System.Drawing.Size(85, 21);
            this.numChevaux.TabIndex = 7;
            // lblConditions
            this.lblConditions.AutoSize = true;
            this.lblConditions.Location = new System.Drawing.Point(20, 108);
            this.lblConditions.Name = "lblConditions";
            this.lblConditions.Size = new System.Drawing.Size(500, 21);
            this.lblConditions.TabIndex = 8;
            this.lblConditions.Text = "Conditions de participation (laissez les âges vides si aucune limite ne s'applique)";
            // lblSexe
            this.lblSexe.AutoSize = true;
            this.lblSexe.Location = new System.Drawing.Point(20, 139);
            this.lblSexe.Name = "lblSexe";
            this.lblSexe.Size = new System.Drawing.Size(55, 21);
            this.lblSexe.TabIndex = 9;
            this.lblSexe.Text = "Sexe";
            // cboSexe
            this.cboSexe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSexe.Items.AddRange(new object[] { "Sans condition", "Mâles", "Femelles" });
            this.cboSexe.Location = new System.Drawing.Point(75, 135);
            this.cboSexe.Name = "cboSexe";
            this.cboSexe.Size = new System.Drawing.Size(150, 21);
            this.cboSexe.TabIndex = 10;
            // lblAgeMin
            this.lblAgeMin.AutoSize = true;
            this.lblAgeMin.Location = new System.Drawing.Point(265, 139);
            this.lblAgeMin.Name = "lblAgeMin";
            this.lblAgeMin.Size = new System.Drawing.Size(90, 21);
            this.lblAgeMin.TabIndex = 11;
            this.lblAgeMin.Text = "Âge minimum";
            // txtAgeMin
            this.txtAgeMin.Location = new System.Drawing.Point(355, 135);
            this.txtAgeMin.Name = "txtAgeMin";
            this.txtAgeMin.Size = new System.Drawing.Size(62, 21);
            this.txtAgeMin.TabIndex = 12;
            // lblAgeMax
            this.lblAgeMax.AutoSize = true;
            this.lblAgeMax.Location = new System.Drawing.Point(455, 139);
            this.lblAgeMax.Name = "lblAgeMax";
            this.lblAgeMax.Size = new System.Drawing.Size(95, 21);
            this.lblAgeMax.TabIndex = 13;
            this.lblAgeMax.Text = "Âge maximum";
            // txtAgeMax
            this.txtAgeMax.Location = new System.Drawing.Point(550, 135);
            this.txtAgeMax.Name = "txtAgeMax";
            this.txtAgeMax.Size = new System.Drawing.Size(65, 21);
            this.txtAgeMax.TabIndex = 14;
            // lblAllocations
            this.lblAllocations.AutoSize = true;
            this.lblAllocations.Location = new System.Drawing.Point(20, 189);
            this.lblAllocations.Name = "lblAllocations";
            this.lblAllocations.Size = new System.Drawing.Size(300, 21);
            this.lblAllocations.TabIndex = 15;
            this.lblAllocations.Text = "Allocations par place (€)";
            // lblPremier
            this.lblPremier.AutoSize = true;
            this.lblPremier.Location = new System.Drawing.Point(20, 216);
            this.lblPremier.Name = "lblPremier";
            this.lblPremier.Size = new System.Drawing.Size(99, 21);
            this.lblPremier.TabIndex = 16;
            this.lblPremier.Text = "1re place";
            // numPremier
            this.numPremier.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.numPremier.Location = new System.Drawing.Point(20, 236);
            this.numPremier.Name = "numPremier";
            this.numPremier.Size = new System.Drawing.Size(99, 21);
            this.numPremier.TabIndex = 17;
            // lblDeuxieme
            this.lblDeuxieme.AutoSize = true;
            this.lblDeuxieme.Location = new System.Drawing.Point(144, 216);
            this.lblDeuxieme.Name = "lblDeuxieme";
            this.lblDeuxieme.Size = new System.Drawing.Size(99, 21);
            this.lblDeuxieme.TabIndex = 18;
            this.lblDeuxieme.Text = "2e place";
            // numDeuxieme
            this.numDeuxieme.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.numDeuxieme.Location = new System.Drawing.Point(144, 236);
            this.numDeuxieme.Name = "numDeuxieme";
            this.numDeuxieme.Size = new System.Drawing.Size(99, 21);
            this.numDeuxieme.TabIndex = 19;
            // lblTroisieme
            this.lblTroisieme.AutoSize = true;
            this.lblTroisieme.Location = new System.Drawing.Point(268, 216);
            this.lblTroisieme.Name = "lblTroisieme";
            this.lblTroisieme.Size = new System.Drawing.Size(99, 21);
            this.lblTroisieme.TabIndex = 20;
            this.lblTroisieme.Text = "3e place";
            // numTroisieme
            this.numTroisieme.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.numTroisieme.Location = new System.Drawing.Point(268, 236);
            this.numTroisieme.Name = "numTroisieme";
            this.numTroisieme.Size = new System.Drawing.Size(99, 21);
            this.numTroisieme.TabIndex = 21;
            // lblQuatrieme
            this.lblQuatrieme.AutoSize = true;
            this.lblQuatrieme.Location = new System.Drawing.Point(392, 216);
            this.lblQuatrieme.Name = "lblQuatrieme";
            this.lblQuatrieme.Size = new System.Drawing.Size(99, 21);
            this.lblQuatrieme.TabIndex = 22;
            this.lblQuatrieme.Text = "4e place";
            // numQuatrieme
            this.numQuatrieme.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.numQuatrieme.Location = new System.Drawing.Point(392, 236);
            this.numQuatrieme.Name = "numQuatrieme";
            this.numQuatrieme.Size = new System.Drawing.Size(99, 21);
            this.numQuatrieme.TabIndex = 23;
            // lblCinquieme
            this.lblCinquieme.AutoSize = true;
            this.lblCinquieme.Location = new System.Drawing.Point(516, 216);
            this.lblCinquieme.Name = "lblCinquieme";
            this.lblCinquieme.Size = new System.Drawing.Size(99, 21);
            this.lblCinquieme.TabIndex = 24;
            this.lblCinquieme.Text = "5e place";
            // numCinquieme
            this.numCinquieme.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.numCinquieme.Location = new System.Drawing.Point(516, 236);
            this.numCinquieme.Name = "numCinquieme";
            this.numCinquieme.Size = new System.Drawing.Size(99, 21);
            this.numCinquieme.TabIndex = 25;
            // btnValider
            this.btnValider.Location = new System.Drawing.Point(415, 289);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(95, 30);
            this.btnValider.TabIndex = 26;
            this.btnValider.Text = "Valider";
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);
            // btnAnnuler
            this.btnAnnuler.Location = new System.Drawing.Point(520, 289);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(95, 30);
            this.btnAnnuler.TabIndex = 27;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // FrmAjoutCourses
            this.AcceptButton = this.btnValider;
            this.CancelButton = this.btnAnnuler;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(636, 339);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.lblHippodrome);
            this.Controls.Add(this.cboHippodrome);
            this.Controls.Add(this.lblChevaux);
            this.Controls.Add(this.numChevaux);
            this.Controls.Add(this.lblConditions);
            this.Controls.Add(this.lblSexe);
            this.Controls.Add(this.cboSexe);
            this.Controls.Add(this.lblAgeMin);
            this.Controls.Add(this.txtAgeMin);
            this.Controls.Add(this.lblAgeMax);
            this.Controls.Add(this.txtAgeMax);
            this.Controls.Add(this.lblAllocations);
            this.Controls.Add(this.lblPremier);
            this.Controls.Add(this.numPremier);
            this.Controls.Add(this.lblDeuxieme);
            this.Controls.Add(this.numDeuxieme);
            this.Controls.Add(this.lblTroisieme);
            this.Controls.Add(this.numTroisieme);
            this.Controls.Add(this.lblQuatrieme);
            this.Controls.Add(this.numQuatrieme);
            this.Controls.Add(this.lblCinquieme);
            this.Controls.Add(this.numCinquieme);
            this.Controls.Add(this.btnValider);
            this.Controls.Add(this.btnAnnuler);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAjoutCourses";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Modifier une course";
            this.Load += new System.EventHandler(this.FrmAjoutCourses_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numChevaux)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPremier)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDeuxieme)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTroisieme)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuatrieme)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCinquieme)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblHippodrome;
        private System.Windows.Forms.ComboBox cboHippodrome;
        private System.Windows.Forms.Label lblChevaux;
        private System.Windows.Forms.NumericUpDown numChevaux;
        private System.Windows.Forms.Label lblConditions;
        private System.Windows.Forms.Label lblSexe;
        private System.Windows.Forms.ComboBox cboSexe;
        private System.Windows.Forms.Label lblAgeMin;
        private System.Windows.Forms.TextBox txtAgeMin;
        private System.Windows.Forms.Label lblAgeMax;
        private System.Windows.Forms.TextBox txtAgeMax;
        private System.Windows.Forms.Label lblAllocations;
        private System.Windows.Forms.Label lblPremier;
        private System.Windows.Forms.NumericUpDown numPremier;
        private System.Windows.Forms.Label lblDeuxieme;
        private System.Windows.Forms.NumericUpDown numDeuxieme;
        private System.Windows.Forms.Label lblTroisieme;
        private System.Windows.Forms.NumericUpDown numTroisieme;
        private System.Windows.Forms.Label lblQuatrieme;
        private System.Windows.Forms.NumericUpDown numQuatrieme;
        private System.Windows.Forms.Label lblCinquieme;
        private System.Windows.Forms.NumericUpDown numCinquieme;
        private System.Windows.Forms.Button btnValider;
        private System.Windows.Forms.Button btnAnnuler;
    }
}
