using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CoursesDAL;
using CoursesBO;

namespace CoursesGUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Ne charger les données que si on n'est pas en mode design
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
                dgvEntraineurs.DataSource = entraineurs;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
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
