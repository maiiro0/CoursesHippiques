using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CoursesDAL;
using CoursesBO;

namespace CoursesGUI
{
    public partial class Form2 : Form
    {
        private Entraineur entraineur;
        private DateTime naissanceInitiale;
        private int ageInitial;

        public Form2(Entraineur ent)
        {
            InitializeComponent();
            entraineur = ent;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            rdoM.Checked = true;
            naissanceInitiale = DateTime.MinValue;

            if (entraineur != null)
            {
                txtPrenom.Text = entraineur.Prenom;
                txtNom.Text = entraineur.Nom;
                txtLocalisation.Text = entraineur.Localisation;

                // En base : "H" = homme, "F" = femme
                string civ = (entraineur.Civilite ?? "").Trim();
                if (civ == "F") rdoMme.Checked = true;
                else rdoM.Checked = true;

                naissanceInitiale = entraineur.Naissance;
                ageInitial = Ages.EnAnnees(entraineur.Naissance, DateTime.Today);
                txtAge.Text = ageInitial.ToString();

                ChargerChevaux(entraineur.Id);
            }
        }

        private void ChargerChevaux(int idEntraineur)
        {
            try
            {
                ChevalDepot depot = new ChevalDepot();
                dgvChevaux.DataSource = depot.ListerParEntraineur(idEntraineur);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrenom.Text) || string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Prénom et Nom sont obligatoires", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLocalisation.Text))
            {
                MessageBox.Show("La localisation est obligatoire", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int age;
            if (!int.TryParse(txtAge.Text, out age) || age < 0 || age > 120)
            {
                MessageBox.Show("L'âge doit être un nombre entre 0 et 120", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (entraineur == null)
                {
                    entraineur = new Entraineur();
                }

                entraineur.Prenom = txtPrenom.Text.Trim();
                entraineur.Nom = txtNom.Text.Trim();
                entraineur.Localisation = txtLocalisation.Text.Trim();

                // La base stocke une date de naissance, le formulaire affiche un âge :
                // si l'âge n'a pas été modifié on garde la vraie date, sinon on la recalcule.
                if (naissanceInitiale != DateTime.MinValue && age == ageInitial)
                    entraineur.Naissance = naissanceInitiale;
                else
                    entraineur.Naissance = DateTime.Today.AddYears(-age);

                // M. -> H ; Mme et Melle -> F (la base ne connaît que H / F)
                entraineur.Civilite = rdoM.Checked ? "H" : "F";

                EntraineurDepot depot = new EntraineurDepot();
                if (entraineur.Id > 0)
                {
                    depot.Modifier(entraineur);
                }
                else
                {
                    depot.Ajouter(entraineur);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
