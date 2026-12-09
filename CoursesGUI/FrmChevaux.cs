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
            // Ouvrir la fenêtre depuis le menu déclenche la lecture de la liste.
            // Le test évite cette lecture quand on dessine le formulaire dans Visual Studio.
            if (!DesignMode)
            {
                ChargerChevaux();
            }
        }

        private void ChargerChevaux()
        {
            try
            {
                ChevalDepot depot = new ChevalDepot();
                List<LigneCheval> Chevaux = depot.Lister();
                // Chaque Ligne Chevaux alimente une ligne de la grille
                dgvChevaux.DataSource = Chevaux;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAjouterCheval_Click(object sender, EventArgs e)
        {
            // null ouvre une fiche vierge. OK signifie que l'ajout a été enregistré
            // et que la grille peut être relue en base pour afficher le nouvel entraîneur.
            FrmAjoutChevaux details = new FrmAjoutChevaux(null);
            if (details.ShowDialog() == DialogResult.OK)
            {
                ChargerChevaux();
            }
        }

        private void btnModifierCheval_Click(object sender, EventArgs e)
        {
            if (dgvChevaux.SelectedRows.Count > 0)
            {
                int idCheval = ((LigneCheval)dgvChevaux.SelectedRows[0].DataBoundItem).Id;
                ChevalDepot depot = new ChevalDepot();
                // La grille contient un résumé. On relit la fiche par son identifiant
                // pour récupérer aussi la civilité et la date de naissance.
                Cheval cheval = depot.Lire(idCheval);

                FrmAjoutChevaux details = new FrmAjoutChevaux(cheval);
                if (details.ShowDialog() == DialogResult.OK)
                {
                    ChargerChevaux();
                }
            }
            else
            {
                MessageBox.Show("Sélectionnez un cheval à modifier", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSupprimerCheval_Click(object sender, EventArgs e)
        {
            if (dgvChevaux.SelectedRows.Count > 0)
            {
                int idCheval = ((LigneCheval)dgvChevaux.SelectedRows[0].DataBoundItem).Id;

                if (MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce cheval ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        ChevalDepot depot = new ChevalDepot();
                        // SQL refuse la suppression si un cheval référence cet entraîneur.
                        // La grille est actualisée uniquement si le dépôt a terminé la suppression.
                        depot.Supprimer(idCheval);
                        ChargerChevaux();
                        MessageBox.Show("Cheval supprimé avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Sélectionnez un cheval à supprimer", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }
}