// Liste les entraîneurs et demande confirmation avant de supprimer un rôle.
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CoursesDAL;
using CoursesBO;

namespace CoursesGUI
{
    // Cette fenêtre affiche la liste. Form2 sert de fiche pour ajouter ou modifier un entraîneur.
    public partial class FrmEntraineurs : Form
    {
        public FrmEntraineurs()
        {
            InitializeComponent();
        }

        private void FrmEntraineurs_Load(object sender, EventArgs e)
        {
            // Ouvrir la fenêtre depuis le menu déclenche la lecture de la liste.
            // Le test évite cette lecture quand on dessine le formulaire dans Visual Studio.
            if (!DesignMode)
            {
                ChargerEntraineurs();
            }
        }

        private void ChargerEntraineurs()
        {
            try
            {
                EntraineurDepot depot = new EntraineurDepot();
                List<LigneEntraineur> entraineurs = depot.Lister();
                // Chaque LigneEntraineur alimente une ligne de la grille, y compris le nombre de chevaux.
                dgvEntraineurs.DataSource = entraineurs;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            // null ouvre une fiche vierge. OK signifie que l'ajout a été enregistré
            // et que la grille peut être relue en base pour afficher le nouvel entraîneur.
            Form2 details = new Form2(null);
            if (details.ShowDialog() == DialogResult.OK)
            {
                ChargerEntraineurs();
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvEntraineurs.SelectedRows.Count > 0)
            {
                int idEntraineur = ((LigneEntraineur)dgvEntraineurs.SelectedRows[0].DataBoundItem).Id;
                EntraineurDepot depot = new EntraineurDepot();
                // La grille contient un résumé. On relit la fiche par son identifiant
                // pour récupérer aussi la civilité et la date de naissance.
                Entraineur entraineur = depot.Lire(idEntraineur);

                Form2 details = new Form2(entraineur);
                if (details.ShowDialog() == DialogResult.OK)
                {
                    ChargerEntraineurs();
                }
            }
            else
            {
                MessageBox.Show("Sélectionnez un entraîneur à modifier", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvEntraineurs.SelectedRows.Count > 0)
            {
                int idEntraineur = ((LigneEntraineur)dgvEntraineurs.SelectedRows[0].DataBoundItem).Id;

                if (MessageBox.Show("Êtes-vous sûr de vouloir supprimer cet entraîneur ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        EntraineurDepot depot = new EntraineurDepot();
                        // SQL refuse la suppression si un cheval référence cet entraîneur.
                        // La grille est actualisée uniquement si le dépôt a terminé la suppression.
                        depot.Supprimer(idEntraineur);
                        ChargerEntraineurs();
                        MessageBox.Show("Entraîneur supprimé avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Sélectionnez un entraîneur à supprimer", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
