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

                Titrer("Date", "Date", "dd/MM/yyyy");
                Titrer("NbChevaux", "Chevaux max.");
                Titrer("Nom", "Libellé");
                Titrer("Sexe", "Sexe");
                Titrer("AgeMin", "Âge min.");
                Titrer("AgeMax", "Âge max.");
                Titrer("PremiereAllocation", "1re alloc. (€)", "N0");
                Titrer("DeuxiemeAllocation", "2e alloc. (€)", "N0");
                Titrer("TroisiemeAllocation", "3e alloc. (€)", "N0");
                Titrer("QuatriemeAllocation", "4e alloc. (€)", "N0");
                Titrer("CinquiemeAllocation", "5e alloc. (€)", "N0");
                Titrer("Hyppodrome", "Hippodrome");
                dgvCourses.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Met des titres lisibles sur les colonnes du tableau.
        private void Titrer(string colonne, string titre, string format = null)
        {
            DataGridViewColumn col = dgvCourses.Columns[colonne];
            if (col == null) return;
            col.HeaderText = titre;
            if (format != null) col.DefaultCellStyle.Format = format;
        }

        private void btnAjouterCourse_Click(object sender, EventArgs e)
        {
            // null ouvre une fiche vierge.
            using (FrmAjoutCourses details = new FrmAjoutCourses(null))
            {
                if (details.ShowDialog(this) == DialogResult.OK)
                    ChargerCourses();
            }
        }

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

            if (MessageBox.Show("Êtes-vous sûr de vouloir supprimer cette course ?", "Confirmation",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    GestionCourses.SupprimerCourse(idCourse);
                    ChargerCourses();
                    MessageBox.Show("Course supprimée avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
