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
    public partial class Form2 : Form
    {
        private Entraineur entraineur;

        public Form2(Entraineur ent)
        {
            InitializeComponent();
            entraineur = ent;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (entraineur != null)
            {
                txtPrenom.Text = entraineur.Prenom;
                txtNom.Text = entraineur.Nom;
                txtLocalisation.Text = entraineur.Localisation;
            }
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrenom.Text) || string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Prénom et Nom sont obligatoires", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (entraineur == null)
                {
                    entraineur = new Entraineur();
                }

                entraineur.Prenom = txtPrenom.Text;
                entraineur.Nom = txtNom.Text;
                entraineur.Localisation = txtLocalisation.Text;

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
