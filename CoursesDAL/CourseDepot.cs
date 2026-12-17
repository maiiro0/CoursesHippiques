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

        public void Supprimer(int id)
        {
            using (SqlConnection cn = db.Ouvrir())
            using (SqlCommand cmd = cn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM dbo.course WHERE id_course = @id";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
