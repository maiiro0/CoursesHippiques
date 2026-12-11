// Charge les choix et envoie la fiche du cheval à la BLL pour validation.
using CoursesBLL;
using CoursesBO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoursesGUI
{
    public partial class FrmAjoutChevaux : Form
    {
        // null = création ; non null = modification de la fiche transmise par la liste
        private Cheval cheval;

        public FrmAjoutChevaux(Cheval c)
        {
            InitializeComponent();
            cheval = c;
        }

        private void FrmAjoutChevaux_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            try
            {
                // Les quatre listes déroulantes viennent des référentiels (BLL -> DAL)
                Remplir(cboCouleur, GestionChevaux.Couleurs());
                Remplir(cboSpecialite, GestionChevaux.Specialites());
                Remplir(cboProprietaire, GestionChevaux.Proprietaires());
                Remplir(cboEntraineur, GestionChevaux.Entraineurs());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dtpNaissance.MaxDate = DateTime.Today;   // pas de naissance dans le futur
            rdoMale.Checked = true;

            if (cheval != null)
            {
                // Modification : on préremplit les champs avec la fiche existante
                Text = "Modifier un cheval";
                txtNom.Text = cheval.Nom;
                txtPere.Text = cheval.Pere;
                txtMere.Text = cheval.Mere;
                dtpNaissance.Value = cheval.Naissance.Date > DateTime.Today ? DateTime.Today : cheval.Naissance.Date;
                if (cheval.EstMale) rdoMale.Checked = true; else rdoFemelle.Checked = true;

                cboCouleur.SelectedValue = cheval.IdCouleur;
                cboSpecialite.SelectedValue = cheval.IdSpecialite;
                // Les listes utilisent l'identifiant pour sélectionner chaque personne.
                cboProprietaire.SelectedValue = cheval.Proprietaire?.Id;
                cboEntraineur.SelectedValue = cheval.Entraineur?.Id;
            }
            else
            {
                // Création : aucune valeur choisie par défaut
                Text = "Ajouter un cheval";
                cboCouleur.SelectedIndex = -1;
                cboSpecialite.SelectedIndex = -1;
                cboProprietaire.SelectedIndex = -1;
                cboEntraineur.SelectedIndex = -1;
            }

            AfficherAge();
        }

        private void dtpNaissance_ValueChanged(object sender, EventArgs e)
        {
            AfficherAge();
        }

        // L'âge n'est pas saisi : il est calculé à partir de la date de naissance.
        private void AfficherAge()
        {
            int age = Ages.EnAnnees(dtpNaissance.Value.Date, DateTime.Today);
            lblAgeValeur.Text = age + (age > 1 ? " ans" : " an");
        }

        private static void Remplir(ComboBox cbo, List<Choix> choix)
        {
            cbo.DisplayMember = "Libelle";
            cbo.ValueMember = "Id";
            cbo.DataSource = choix;
        }

        // 0 si rien n'est sélectionné (la BLL refuse les identifiants <= 0)
        private static int IdChoisi(ComboBox cbo)
        {
            return cbo.SelectedValue is int ? (int)cbo.SelectedValue : 0;
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            try
            {
                // On construit un nouvel objet : la fiche d'origine reste intacte si l'enregistrement échoue.
                Cheval c = new Cheval();
                c.Id = cheval != null ? cheval.Id : 0;
                c.Nom = txtNom.Text.Trim();
                c.Pere = txtPere.Text.Trim();
                c.Mere = txtMere.Text.Trim();
                c.Naissance = dtpNaissance.Value.Date;
                c.EstMale = rdoMale.Checked;
                c.IdCouleur = IdChoisi(cboCouleur);
                c.IdSpecialite = IdChoisi(cboSpecialite);
                // Les personnes existent déjà en base. Leur Id suffit pour enregistrer le lien.
                c.Proprietaire = new Proprietaire { Id = IdChoisi(cboProprietaire) };
                c.Entraineur = new Entraineur { Id = IdChoisi(cboEntraineur) };

                // Les règles métier (champs obligatoires, longueurs...) sont vérifiées par la BLL.
                // Un identifiant positif vient de la base. Une nouvelle fiche a l'identifiant 0.
                if (c.Id > 0)
                    GestionChevaux.ModifierCheval(c);
                else
                    GestionChevaux.CreerCheval(c);

                // La liste attend ce résultat pour recharger ses lignes
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (RegleMetierException ex)
            {
                MessageBox.Show(ex.Message, "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
