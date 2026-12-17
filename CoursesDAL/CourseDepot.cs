// Lit les courses et permet de supprimer une course par son identifiant.
using CoursesBO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace CoursesDAL
{
    public class CourseDepot : ICourseDepot
    {
        private readonly ConnexionSql db;

        public CourseDepot(ConnexionSql db)
        {
            this.db = db;
        }

        // La jointure récupère le nom de l’hippodrome pour le tableau.
        // Les noms après AS sont ceux utilisés par le reader.
        private const string RequeteBase = @"
            SELECT c.id_course AS Id,
                   c.date_course AS Date,
                   c.nb_chevaux_autorises_course AS NbChevaux,
                   c.libelle_course AS Nom,
                   c.sexe_condition_course AS Sexe,
                   c.age_min_condition_course AS AgeMin,
                   c.age_max_condition_course AS AgeMax,
                   c.premiere_allocation AS PremiereAllocation,
                   c.deuxieme_allocation AS DeuxiemeAllocation,
                   c.troisieme_allocation AS TroisiemeAllocation,
                   c.quatrieme_allocation AS QuatriemeAllocation,
                   c.cinquieme_allocation AS CinquiemeAllocation,
                   hy.libelle_hyppodrome AS Hyppodrome
            FROM dbo.course c
            JOIN dbo.hyppodrome hy ON hy.id_hyppodrome = c.id_hyppodrome";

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
                        // Chaque ligne lue en base correspond à une course du tableau.
                        while (reader.Read())
                        {
                            courses.Add(new LigneCourse
                            {
                                Id = (int)reader["Id"],
                                Date = (DateTime)reader["Date"],
                                NbChevaux = (int)reader["NbChevaux"],
                                Nom = reader["Nom"].ToString().TrimEnd(),
                                // Le champ nchar(5) ajoute des espaces après M ou F.
                                Sexe = reader["Sexe"].ToString().TrimEnd(),
                                // Si la base renvoie NULL, la case reste vide.
                                AgeMin = reader["AgeMin"] as int?,
                                AgeMax = reader["AgeMax"] as int?,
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
                throw new Exception("Erreur SQL lors de la lecture des courses: " + ex.Message);
            }

            return courses;
        }

        // Renvoie null si la course a été supprimée.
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

                    // Read avance sur la première ligne et renvoie false si elle n’existe pas.
                    if (!monReader.Read())
                        return null;

                    // Pour la fiche, on récupère l’identifiant de l’hippodrome.
                    Course uneCourse = new Course();
                    uneCourse.Id = (int)monReader["id_course"];
                    uneCourse.Date = (DateTime)monReader["date_course"];
                    uneCourse.NbChevaux = (int)monReader["nb_chevaux_autorises_course"];
                    uneCourse.Nom = monReader["libelle_course"].ToString().TrimEnd();
                    uneCourse.Sexe = monReader["sexe_condition_course"].ToString().TrimEnd();
                    uneCourse.AgeMin = monReader["age_min_condition_course"] as int?;
                    uneCourse.AgeMax = monReader["age_max_condition_course"] as int?;
                    uneCourse.PremiereAllocation = (int)monReader["premiere_allocation"];
                    uneCourse.DeuxiemeAllocation = (int)monReader["deuxieme_allocation"];
                    uneCourse.TroisiemeAllocation = (int)monReader["troisieme_allocation"];
                    uneCourse.QuatriemeAllocation = (int)monReader["quatrieme_allocation"];
                    uneCourse.CinquiemeAllocation = (int)monReader["cinquieme_allocation"];
                    uneCourse.IdHyppodrome = (int)monReader["id_hyppodrome"];
                    return uneCourse;
                }
            }      
        }

        private static RegleMetierException ReferenceRefusee(SqlException ex)
        {
            return new RegleMetierException("L'hippodrome choisi n'existe plus.", "Hippodrome", ex);
        }

        // Insère la course et renvoie l'identifiant créé par SQL Server.
        public int Ajouter(Course uneCourse)
        {
            try
            {
                using (SqlConnection cn = db.Ouvrir())
                using (SqlCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT dbo.course
                        (date_course, nb_chevaux_autorises_course, libelle_course, sexe_condition_course, age_min_condition_course, age_max_condition_course, premiere_allocation, deuxieme_allocation, troisieme_allocation, quatrieme_allocation, cinquieme_allocation, id_hyppodrome)
                        OUTPUT INSERTED.id_course
                        VALUES (@date, @nbChevauxAutorises, @libelle, @sexe, @ageMin, @ageMax, @alloc1, @alloc2, @alloc3, @alloc4, @alloc5, @idHyppodrome)";
                    cmd.Parameters.AddWithValue("@date", uneCourse.Date.Date);
                    cmd.Parameters.AddWithValue("@nbChevauxAutorises", uneCourse.NbChevaux);
                    cmd.Parameters.AddWithValue("@libelle", uneCourse.Nom);
                    cmd.Parameters.AddWithValue("@sexe", string.IsNullOrEmpty(uneCourse.Sexe) ? (object)DBNull.Value : uneCourse.Sexe);
                    cmd.Parameters.AddWithValue("@ageMin", (object)uneCourse.AgeMin ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ageMax", (object)uneCourse.AgeMax ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@alloc1", uneCourse.PremiereAllocation);
                    cmd.Parameters.AddWithValue("@alloc2", uneCourse.DeuxiemeAllocation);
                    cmd.Parameters.AddWithValue("@alloc3", uneCourse.TroisiemeAllocation);
                    cmd.Parameters.AddWithValue("@alloc4", uneCourse.QuatriemeAllocation);
                    cmd.Parameters.AddWithValue("@alloc5", uneCourse.CinquiemeAllocation);
                    cmd.Parameters.AddWithValue("@idHyppodrome", uneCourse.IdHyppodrome);
                    return (int)cmd.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) throw ReferenceRefusee(ex);   // clé étrangère refusée
                throw;
            }
        }
        // On conserve le code de la course sélectionnée dans la liste.
        public void Modifier(Course course)
        {
            using (SqlConnection cn = db.Ouvrir())
            using (SqlCommand cmd = cn.CreateCommand())
            {
                // Le nombre de places doit couvrir les engagements déjà enregistrés.
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.engager WHERE id_course = @id";
                cmd.Parameters.AddWithValue("@id", course.Id);
                int nbEngages = (int)cmd.ExecuteScalar();
                if (course.NbChevaux < nbEngages)
                    throw new RegleMetierException("Il y a déjà " + nbEngages + " chevaux engagés dans cette course.");

                cmd.CommandText = @"UPDATE dbo.course
                                    SET libelle_course = @nom, date_course = @date,
                                        id_hyppodrome = @hippodrome,
                                        nb_chevaux_autorises_course = @nbChevaux,
                                        sexe_condition_course = @sexe,
                                        age_min_condition_course = @ageMin,
                                        age_max_condition_course = @ageMax,
                                        premiere_allocation = @premiere,
                                        deuxieme_allocation = @deuxieme,
                                        troisieme_allocation = @troisieme,
                                        quatrieme_allocation = @quatrieme,
                                        cinquieme_allocation = @cinquieme
                                    WHERE id_course = @id";

                cmd.Parameters.AddWithValue("@nom", course.Nom);
                cmd.Parameters.AddWithValue("@date", course.Date);
                cmd.Parameters.AddWithValue("@hippodrome", course.IdHyppodrome);
                cmd.Parameters.AddWithValue("@nbChevaux", course.NbChevaux);

                // Une condition laissée vide correspond à NULL dans SQL Server.
                cmd.Parameters.AddWithValue("@sexe", string.IsNullOrEmpty(course.Sexe) ? (object)DBNull.Value : course.Sexe);
                cmd.Parameters.AddWithValue("@ageMin", (object)course.AgeMin ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ageMax", (object)course.AgeMax ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@premiere", course.PremiereAllocation);
                cmd.Parameters.AddWithValue("@deuxieme", course.DeuxiemeAllocation);
                cmd.Parameters.AddWithValue("@troisieme", course.TroisiemeAllocation);
                cmd.Parameters.AddWithValue("@quatrieme", course.QuatriemeAllocation);
                cmd.Parameters.AddWithValue("@cinquieme", course.CinquiemeAllocation);

                if (cmd.ExecuteNonQuery() == 0)
                    throw new RegleMetierException("Cette course n'existe plus.");
            }
        }

        public void Supprimer(int id)
        {
            using (SqlConnection cn = db.Ouvrir())
            using (SqlCommand cmd = cn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM dbo.course WHERE id_course = @id";
                cmd.Parameters.AddWithValue("@id", id);
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    // 547 : des chevaux sont encore engagés dans cette course.
                    if (ex.Number == 547)
                        throw new RegleMetierException("Impossible de supprimer : des chevaux sont engagés dans cette course.", null, ex);
                    throw;
                }
            }
        }
    }
}
