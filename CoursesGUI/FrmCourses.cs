// Affiche la liste des courses par date.
using CoursesBLL;
using CoursesBO;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CoursesGUI
{
    public partial class FrmCourses : Form
    {
        public FrmCourses()
        {
            InitializeComponent();
            // On remplit le tableau à l'ouverture du formulaire.
            Load += FrmCourses_Load;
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

                // L'identifiant sert à retrouver la course, inutile de l'afficher.
                if (dgvCourses.Columns["Id"] != null)
                    dgvCourses.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // TODO Ajout : créer ici btnAjouterCourse_Click et le relier au bouton Ajouter dans le concepteur.
        // Ouvrir FrmAjoutCourses(null) puis appeler ChargerCourses() si la fiche renvoie DialogResult.OK.

        private void btnModifierCourse_Click(object sender, EventArgs e)
        {
            if (dgvCourses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez une course à modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // La ligne affiche le nom de l'hippodrome. On relit la fiche pour avoir son identifiant.
                int idCourse = ((LigneCourse)dgvCourses.SelectedRows[0].DataBoundItem).Id;
                Course course = GestionCourses.GetCourse(idCourse);
                if (course == null)
                {
                    MessageBox.Show("Cette course n'existe plus. La liste va être actualisée.");
                    ChargerCourses();
                    return;
                }

                // Comme pour les chevaux, on actualise la liste après validation.
                using (FrmAjoutCourses details = new FrmAjoutCourses(course))
                {
                    if (details.ShowDialog() == DialogResult.OK)
                        ChargerCourses();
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
