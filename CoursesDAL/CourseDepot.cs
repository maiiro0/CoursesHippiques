using CoursesBO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoursesDAL
{
    public class CourseDepot
    {
        private readonly ConnexionSql db;

        public CourseDepot(ConnexionSql db)
        {
            this.db = db;
        }

        private const string RequeteBase = @"
            SELECT c.id_course,
                   c.date_course,
                   c.nb_chevaux_autorises_course,
                   c.libelle_course,
                   c.sexe_condition_course,
                   c.age_min_condition_course,
                   c.age_max_condition_course,
                   c.premiere_allocation,
                   c.deuxieme_allocation,
                   c.troisieme_allocation,
                   c.quatrieme_allocation,
                   c.cinquieme_allocation,
                   hy.libelle_hippodrome AS Hyppodrome,
            FROM dbo.course c
            JOIN dbo.Hyppodrome hy ON hy. id_hippodrome = c.id_hippodrome";

        public List<LigneCourse> Lister()
        {
            return Executer(RequeteBase + " ORDER BY c.date_course");
        }

        private List<LigneCourse> Executer(string requete)
        {
            List<LigneCourse> courses = new List<LigneCourse>();

            try
            {
                using (SqlConnection cn = db.Ouvrir())
                using (SqlCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText = requete;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            courses.Add(new LigneCourse
                            {
                                Id = (int)reader["Id"],
                                Date = (DateTime)reader["Date"],
                                NbChevaux = (int)reader["NbChevaux"],
                                Nom = reader["Nom"].ToString(),
                                Sexe = (char)reader["Sexe"],
                                AgeMin = (int)reader["AgeMin"],
                                AgeMax = (int)reader["AgeMax"],
                                PremiereAllocation = (int)reader["PremiereAllocation"],
                                DeuxiemeAllocation = (int)reader["DeuxiemeAllocation"],
                                TroisiemeAllocation = (int)reader["TroisiemeAllocation"],
                                QuatriemeAllocation = (int)reader["QuatriemeAllocation"],
                                CinquiemeAllocation = (int)reader["CinquiemeAllocation"],
                                Hyppodrome = reader["Hyppodrome"].ToString(),
                            });
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Erreur SQL lors de la lecture des chevaux: " + ex.Message);
            }

            return courses;
        }

        // Relit une course avec ses quatre identifiants ; null s'il n'existe plus
        public Course Lire(int id)
        {
            using (SqlConnection cn = db.Ouvrir())
            using (SqlCommand cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"SELECT *
                                    FROM dbo.course WHERE id_course = @id";
                cmd.Parameters.AddWithValue("@id", id);

                using (SqlDataReader monReader = cmd.ExecuteReader())
                {

                    Course uneCourse = new Course();
                    uneCourse.id_course = (int)monReader["id_course"];
                    uneCourse.Date_course = (DateTime)monReader["date_course"];
                    uneCourse.nb_chevaux_autorises_course = (int)monReader["nb_chevaux_autorises_course"];
                    uneCourse.libelle_course = monReader["libelle_course"].ToString();
                    uneCourse.sexe_condition_course = monReader["sexe_condition_course"].ToString();
                    uneCourse.age_min_condition_course = (int)monReader["age_min_condition_course"];
                    uneCourse.age_max_condition_course = (int)monReader["age_max_condition_course"];
                    uneCourse.premiere_allocation = (int)monReader["premiere_allocation"];
                    uneCourse.deuxieme_allocation = (int)monReader["deuxieme_allocation"];
                    uneCourse.troisieme_allocation = (int)monReader["troisieme_allocation"];
                    uneCourse.quatrieme_allocation = (int)monReader["quatrieme_allocation"];
                    uneCourse.cinquieme_allocation = (int)monReader["cinquieme_allocation"];
                    uneCourse.id_hyppodrome = monReader["id_hyppodrome"].ToString();
                    return uneCourse;
                }
            }      
        }
        /*
        // Cette méthode insert un cheval passé en paramètre dans la BD
        public int Ajouter(Cheval unCheval)
        {
            try
            {
                using (SqlConnection cn = db.Ouvrir())
                using (SqlCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT dbo.cheval
                        (nom_cheval, date_naissance_cheval, sexe_cheval, nom_pere_cheval, nom_mere_cheval,
                        id_couleur, id_specialite, id_proprietaire, id_entraineur)
                        OUTPUT INSERTED.id_cheval
                        VALUES (@nom, @date, @sexe, @pere, @mere, @couleur, @spec, @proprio, @ent)";
                    cmd.Parameters.AddWithValue("@nom", unCheval.Nom.Trim());
                    cmd.Parameters.AddWithValue("@date", unCheval.Naissance.Date);
                    cmd.Parameters.AddWithValue("@sexe", (byte)(unCheval.EstMale ? 1 : 0));
                    cmd.Parameters.AddWithValue("@pere", unCheval.Pere.Trim());
                    cmd.Parameters.AddWithValue("@mere", unCheval.Mere.Trim());
                    cmd.Parameters.AddWithValue("@couleur", unCheval.IdCouleur);
                    cmd.Parameters.AddWithValue("@spec", unCheval.IdSpecialite);
                    cmd.Parameters.AddWithValue("@proprio", unCheval.IdProprietaire);
                    cmd.Parameters.AddWithValue("@ent", unCheval.IdEntraineur);
                    return (int)cmd.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) throw ReferenceRefusee(ex);   // clé étrangère refusée
                throw;
            }
        }

        // Cette méthode modifie un cheval passé en paramètre dans la BD
        public void Modifier(Cheval unCheval)
        {
            try
            {
                using (SqlConnection cn = db.Ouvrir())
                using (SqlCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText = @"UPDATE dbo.cheval SET nom_cheval = @nom, date_naissance_cheval = @date,
                    sexe_cheval = @sexe, nom_pere_cheval = @pere, nom_mere_cheval = @mere,
                    id_couleur = @couleur, id_specialite = @spec, id_proprietaire = @proprio,
                    id_entraineur = @ent
                    WHERE id_cheval = @id";
                    cmd.Parameters.AddWithValue("@nom", unCheval.Nom.Trim());
                    cmd.Parameters.AddWithValue("@date", unCheval.Naissance.Date);
                    cmd.Parameters.AddWithValue("@sexe", (byte)(unCheval.EstMale ? 1 : 0));
                    cmd.Parameters.AddWithValue("@pere", unCheval.Pere.Trim());
                    cmd.Parameters.AddWithValue("@mere", unCheval.Mere.Trim());
                    cmd.Parameters.AddWithValue("@couleur", unCheval.IdCouleur);
                    cmd.Parameters.AddWithValue("@spec", unCheval.IdSpecialite);
                    cmd.Parameters.AddWithValue("@proprio", unCheval.IdProprietaire);
                    cmd.Parameters.AddWithValue("@ent", unCheval.IdEntraineur);
                    cmd.Parameters.AddWithValue("@id", unCheval.Id);
                    if (cmd.ExecuteNonQuery() == 0)                 // on attend exactement une ligne
                        throw new RegleMetierException("Ce cheval n'existe plus. La liste va être actualisée.");
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) throw ReferenceRefusee(ex);
                throw;
            }
        }*/

        // Cette méthode supprime de la BD un utilisateur dont l'id est passé en paramètre
        public void Supprimer(int id)
        {
            try
            {
                using (SqlConnection cn = db.Ouvrir())
                using (SqlCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM dbo.course WHERE id_course = @id";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw;
            }
        }
    }
}
