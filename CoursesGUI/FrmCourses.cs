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
    public partial class FrmCourses : Form
    {
        public FrmCourses()
        {
            InitializeComponent();
        }

        private void FrmCourses_Load(object sender, EventArgs e)
        {
            // Le test évite la lecture en base quand on dessine le formulaire dans Visual Studio.
            if (!DesignMode)
            {
                ChargerCourses();
            }
        }

        private void ChargerCourses()
        {
            try
            {
                // La GUI ne parle qu'à la BLL (jamais directement à la DAL).
                List<LigneCourse> courses = GestionCourses.GetCourses();
                dgvCourses.DataSource = courses;

                // L'identifiant sert à retrouver le cheval, inutile de l'afficher.
                if (dgvCourses.Columns["Id"] != null)
                    dgvCourses.Columns["Id"].Visible = false;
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

        private void btnSupprimerCourse_Click(object sender, EventArgs e)
        {
            if (dgvCourses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez une course à supprimer", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idCourse = ((LigneCourse)dgvCourses.SelectedRows[0].DataBoundItem).Id;

            if (MessageBox.Show("Êtes-vous sûr de vouloir supprimer cet course ?", "Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    GestionCourses.SupprimerCourse(idCourse);
                    ChargerCourses();
                    MessageBox.Show("Course supprimé avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
