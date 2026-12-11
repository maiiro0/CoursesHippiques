// Affiche la liste des chevaux et gère les actions sur la sélection.
using CoursesBLL;
using CoursesBO;
using CoursesDAL;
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
    public partial class FrmChevaux : Form
    {
        public FrmChevaux()
        {
            InitializeComponent();
        }

        private void FrmChevaux_Load(object sender, EventArgs e)
        {
            // Le test évite la lecture en base quand on dessine le formulaire dans Visual Studio.
            if (!DesignMode)
            {
                ChargerChevaux();
            }
        }

        private void ChargerChevaux()
        {
            try
            {
                // La GUI ne parle qu'à la BLL (jamais directement à la DAL).
                List<LigneCheval> chevaux = GestionChevaux.GetChevaux();
                dgvChevaux.DataSource = chevaux;

                // L'identifiant sert à retrouver le cheval, inutile de l'afficher.
                if (dgvChevaux.Columns["Id"] != null)
                    dgvChevaux.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAjouterCheval_Click(object sender, EventArgs e)
        {
            // null ouvre une fiche vierge. OK signifie que l'ajout a été enregistré
            // et que la grille peut être relue en base pour afficher le nouveau cheval.
            FrmAjoutChevaux details = new FrmAjoutChevaux(null);
            if (details.ShowDialog() == DialogResult.OK)
            {
                ChargerChevaux();
            }
        }

        private void btnModifierCheval_Click(object sender, EventArgs e)
        {
            if (dgvChevaux.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez un cheval à modifier", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int idCheval = ((LigneCheval)dgvChevaux.SelectedRows[0].DataBoundItem).Id;

                // La grille contient un résumé (libellés). On relit la fiche complète
                // pour récupérer les identifiants, le sexe, le père et la mère.
                Cheval cheval = GestionChevaux.GetCheval(idCheval);

                if (cheval == null)
                {
                    MessageBox.Show("Ce cheval n'existe plus. La liste va être actualisée.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerChevaux();
                    return;
                }

                FrmAjoutChevaux details = new FrmAjoutChevaux(cheval);
                if (details.ShowDialog() == DialogResult.OK)
                {
                    ChargerChevaux();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimerCheval_Click(object sender, EventArgs e)
        {
            if (dgvChevaux.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez un cheval à supprimer", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idCheval = ((LigneCheval)dgvChevaux.SelectedRows[0].DataBoundItem).Id;

            if (MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce cheval ?", "Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // SQL refuse la suppression si le cheval est engagé dans une course
                    // (le dépôt transforme alors l'erreur en RegleMetierException).
                    GestionChevaux.SupprimerCheval(idCheval);
                    ChargerChevaux();
                    MessageBox.Show("Cheval supprimé avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}