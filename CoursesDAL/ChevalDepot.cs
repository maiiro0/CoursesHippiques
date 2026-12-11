// Lit et enregistre les chevaux, les filtre par entraîneur ou les supprime.
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using CoursesBO;

namespace CoursesDAL
{
    /// Accès aux données des chevaux.
    /// La fiche entraîneur utilise ListerParEntraineur pour afficher ses chevaux.
    public class ChevalDepot : IChevalDepot
    {
        private readonly ConnexionSql db;

        public ChevalDepot(ConnexionSql db)
        {
            this.db = db;
        }

        private const string RequeteBase = @"
            SELECT c.id_cheval AS Id,
                   c.nom_cheval AS Nom,
                   co.libelle_couleur AS Couleur,
                   c.date_naissance_cheval AS Naissance,
                   s.libelle_specialite AS Specialite,
                   ie.prenom_individu + ' ' + ie.nom_individu AS Entraineur,
                   LEFT(ip.prenom_individu, 1) + '.' + ip.nom_individu AS Proprietaire
            FROM dbo.cheval c
            JOIN dbo.couleur co ON co.id_couleur = c.id_couleur
            JOIN dbo.specialite s ON s.id_specialite = c.id_specialite
            JOIN dbo.individu ie ON ie.id_individu = c.id_entraineur
            JOIN dbo.individu ip ON ip.id_individu = c.id_proprietaire";

        public List<LigneCheval> Lister()
        {
            return Executer(RequeteBase + " ORDER BY c.nom_cheval", null);
        }

        public List<LigneCheval> ListerParEntraineur(int idEntraineur)
        {
            // On reprend les colonnes de la liste générale en limitant les lignes à l'entraîneur de la fiche.
            return Executer(RequeteBase + " WHERE c.id_entraineur = @id ORDER BY c.nom_cheval", idEntraineur);
        }

        private List<LigneCheval> Executer(string requete, int? idEntraineur)
        {
            List<LigneCheval> chevaux = new List<LigneCheval>();

            try
            {
                using (SqlConnection cn = db.Ouvrir())
                using (SqlCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText = requete;
                    if (idEntraineur.HasValue)
                        cmd.Parameters.AddWithValue("@id", idEntraineur.Value);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            chevaux.Add(new LigneCheval
                            {
                                Id = (int)reader["Id"],
                                Nom = reader["Nom"].ToString(),
                                Couleur = reader["Couleur"].ToString(),
                                Naissance = (DateTime)reader["Naissance"],
                                Specialite = reader["Specialite"].ToString(),
                                Entraineur = reader["Entraineur"].ToString(),
                                Proprietaire = reader["Proprietaire"].ToString()
                            });
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Erreur SQL lors de la lecture des chevaux: " + ex.Message);
            }

            return chevaux;
        }

        // Récupère un cheval avec son propriétaire et son entraîneur.
        // Retourne null si le cheval n'existe pas.
        public Cheval Lire(int id)
        {
            using (SqlConnection cn = db.Ouvrir())
            using (SqlCommand cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"SELECT c.id_cheval, c.nom_cheval, c.date_naissance_cheval,
                                c.sexe_cheval, c.nom_pere_cheval, c.nom_mere_cheval,
                                c.id_couleur, c.id_specialite, c.id_proprietaire, c.id_entraineur,
                                ip.nom_individu AS NomProprietaire, ip.prenom_individu AS PrenomProprietaire,
                                ip.date_naissance_individu AS NaissanceProprietaire,
                                ip.civilite_individu AS CiviliteProprietaire,
                                ie.nom_individu AS NomEntraineur, ie.prenom_individu AS PrenomEntraineur,
                                ie.date_naissance_individu AS NaissanceEntraineur,
                                ie.civilite_individu AS CiviliteEntraineur, e.localisation_entraineur
                                FROM dbo.cheval c
                                JOIN dbo.proprietaire p ON p.id_proprietaire = c.id_proprietaire
                                JOIN dbo.individu ip ON ip.id_individu = p.id_proprietaire
                                JOIN dbo.entraineur e ON e.id_entraineur = c.id_entraineur
                                JOIN dbo.individu ie ON ie.id_individu = e.id_entraineur
                                WHERE c.id_cheval = @id";
                cmd.Parameters.AddWithValue("@id", id);

                using (SqlDataReader monReader = cmd.ExecuteReader())
                {
                    if (!monReader.Read()) return null;
                    byte sexe = (byte)monReader["sexe_cheval"];       // TINYINT => byte
                    if (sexe > 1)
                        throw new InvalidOperationException("Valeur inattendue pour sexe_cheval : " + sexe);

                    Cheval unCheval = new Cheval();
                    unCheval.Id = (int)monReader["id_cheval"];
                    unCheval.Nom = monReader["nom_cheval"].ToString();
                    unCheval.Naissance = (DateTime)monReader["date_naissance_cheval"];
                    unCheval.EstMale = (sexe == 1);
                    unCheval.Pere = monReader["nom_pere_cheval"].ToString();
                    unCheval.Mere = monReader["nom_mere_cheval"].ToString();
                    unCheval.IdCouleur = (int)monReader["id_couleur"];
                    unCheval.IdSpecialite = (int)monReader["id_specialite"];

                    // Les alias SQL distinguent les deux personnes lues dans la table individu.
                    unCheval.Proprietaire = new Proprietaire
                    {
                        Id = (int)monReader["id_proprietaire"],
                        Nom = monReader["NomProprietaire"].ToString(),
                        Prenom = monReader["PrenomProprietaire"].ToString(),
                        Naissance = (DateTime)monReader["NaissanceProprietaire"],
                        Civilite = monReader["CiviliteProprietaire"].ToString().TrimEnd()
                    };

                    unCheval.Entraineur = new Entraineur
                    {
                        Id = (int)monReader["id_entraineur"],
                        Nom = monReader["NomEntraineur"].ToString(),
                        Prenom = monReader["PrenomEntraineur"].ToString(),
                        Naissance = (DateTime)monReader["NaissanceEntraineur"],
                        Civilite = monReader["CiviliteEntraineur"].ToString().TrimEnd(),
                        Localisation = monReader["localisation_entraineur"].ToString()
                    };

                    return unCheval;
                }
            }
        }

        private static RegleMetierException ReferenceRefusee(SqlException ex)
        {
            return new RegleMetierException(
                "Une des valeurs choisies (couleur, spécialité, propriétaire ou entraîneur) n'existe plus.", null, ex);
        }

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
                    // La table cheval enregistre les identifiants des deux personnes associées.
                    cmd.Parameters.AddWithValue("@proprio", unCheval.Proprietaire.Id);
                    cmd.Parameters.AddWithValue("@ent", unCheval.Entraineur.Id);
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
                    cmd.Parameters.AddWithValue("@proprio", unCheval.Proprietaire.Id);
                    cmd.Parameters.AddWithValue("@ent", unCheval.Entraineur.Id);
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
        }

        // Cette méthode supprime de la BD un utilisateur dont l'id est passé en paramètre
        public void Supprimer(int id)
        {
            try
            {
                using (SqlConnection cn = db.Ouvrir())
                using (SqlCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM dbo.cheval WHERE id_cheval = @id";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)                                // FK_engager_cheval
                    throw new RegleMetierException("Ce cheval est engagé dans une course.", null, ex);
                throw;
            }
        }
    }
}
