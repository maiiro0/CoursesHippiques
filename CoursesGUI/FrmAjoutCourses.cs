// Affiche la course choisie dans la liste et transmet les modifications à la BLL.
using CoursesBLL;
using CoursesBO;
using System;
using System.Windows.Forms;

namespace CoursesGUI
{
    public partial class FrmAjoutCourses : Form
    {
        private Course course;

        public FrmAjoutCourses(Course c)
        {
            InitializeComponent();
            course = c;
        }

        private void FrmAjoutCourses_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            try
            {
                // On affiche le nom de l'hippodrome mais on garde son identifiant pour la base.
                cboHippodrome.DisplayMember = "Libelle";
                cboHippodrome.ValueMember = "Id";
                cboHippodrome.DataSource = GestionCourses.Hippodromes();

                // TODO Ajout : comme dans FrmAjoutChevaux_Load, garder le chargement des hippodromes au-dessus.
                // Si course est null, afficher « Ajouter une course » et laisser la fiche vierge.
                // Sinon, préremplir les champs avec le bloc ci-dessous, jusqu’à la cinquième allocation.
                cboHippodrome.SelectedValue = course.IdHyppodrome;

                txtNom.Text = course.Nom;
                dtpDate.Value = course.Date;
                numChevaux.Value = course.NbChevaux;

                // Sans condition, les deux âges restent vides et les deux sexes sont acceptés.
                cboSexe.SelectedIndex = 0;
                if (course.Sexe == "M") cboSexe.SelectedIndex = 1;
                if (course.Sexe == "F") cboSexe.SelectedIndex = 2;
                txtAgeMin.Text = course.AgeMin.ToString();
                txtAgeMax.Text = course.AgeMax.ToString();

                numPremier.Value = course.PremiereAllocation;
                numDeuxieme.Value = course.DeuxiemeAllocation;
                numTroisieme.Value = course.TroisiemeAllocation;
                numQuatrieme.Value = course.QuatriemeAllocation;
                numCinquieme.Value = course.CinquiemeAllocation;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur de chargement", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        // Une case vide signifie qu'il n'y a pas de limite d'âge.
        private int? LireAge(string texte)
        {
            if (string.IsNullOrWhiteSpace(texte)) return null;

            int age;
            if (!int.TryParse(texte, out age))
                throw new RegleMetierException("Saisissez un âge entier ou laissez la case vide.");
            return age;
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            try
            {
                // On reprend l'identifiant de la course, les autres valeurs viennent de la fiche.
                Course c = new Course();
                // TODO Ajout : reprendre course.Id seulement en modification. Pour une nouvelle course, laisser Id à 0.
                c.Id = course.Id;
                c.Nom = txtNom.Text.Trim();
                c.Date = dtpDate.Value.Date;
                c.NbChevaux = (int)numChevaux.Value;
                if (cboHippodrome.SelectedValue != null)
                    c.IdHyppodrome = (int)cboHippodrome.SelectedValue;

                if (cboSexe.SelectedIndex == 1) c.Sexe = "M";
                if (cboSexe.SelectedIndex == 2) c.Sexe = "F";
                c.AgeMin = LireAge(txtAgeMin.Text);
                c.AgeMax = LireAge(txtAgeMax.Text);

                c.PremiereAllocation = (int)numPremier.Value;
                c.DeuxiemeAllocation = (int)numDeuxieme.Value;
                c.TroisiemeAllocation = (int)numTroisieme.Value;
                c.QuatriemeAllocation = (int)numQuatrieme.Value;
                c.CinquiemeAllocation = (int)numCinquieme.Value;

                // TODO Ajout : si c.Id vaut 0, appeler GestionCourses.CreerCourse(c).
                // Sinon, conserver l’appel à ModifierCourse ci-dessous.
                GestionCourses.ModifierCourse(c);
                // La liste se recharge uniquement si la modification a réussi.
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (RegleMetierException ex)
            {
                MessageBox.Show(ex.Message, "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
