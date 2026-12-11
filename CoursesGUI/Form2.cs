// Vérifie et enregistre la fiche de l’entraîneur et affiche ses chevaux.
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CoursesBLL;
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

            // En modification, la liste nous transmet la fiche existante pour préremplir les champs.
            // En création, il n'y a pas encore d'identifiant pour charger les chevaux.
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
                // La GUI ne parle qu'à la BLL : GestionChevaux a reçu ses dépôts au démarrage (Program.cs).
                dgvChevaux.DataSource = GestionChevaux.GetChevauxParEntraineur(idEntraineur);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvChevaux_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Un double-clic sur l'en-tête (index -1) n'ouvre rien.
            if (e.RowIndex < 0) return;

            LigneCheval ligne = dgvChevaux.Rows[e.RowIndex].DataBoundItem as LigneCheval;
            if (ligne == null) return;

            try
            {
                // On relit la fiche complète du cheval avant de l'ouvrir.
                Cheval cheval = GestionChevaux.GetCheval(ligne.Id);
                if (cheval == null)
                {
                    MessageBox.Show("Ce cheval n'existe plus. La liste va être actualisée.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerChevaux(entraineur.Id);
                    return;
                }

                using (var details = new FrmAjoutChevaux(cheval))
                {
                    // Après modification, la liste est relue (le cheval a pu changer d'entraîneur).
                    if (details.ShowDialog(this) == DialogResult.OK)
                    {
                        ChargerChevaux(entraineur.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            // Chaque contrôle peut rendre la main à l'utilisateur avant toute écriture en base.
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
                // Un identifiant positif vient de la base. Une nouvelle fiche a encore l'identifiant 0.
                if (entraineur.Id > 0)
                {
                    depot.Modifier(entraineur);
                }
                else
                {
                    depot.Ajouter(entraineur);
                }

                // La liste attend ce résultat pour recharger ses lignes après l'enregistrement.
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
            // Les valeurs saisies restent dans les contrôles jusqu'au clic sur Valider.
            // Annuler ferme donc la fiche sans appeler Ajouter ou Modifier.
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
