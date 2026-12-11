// Gère les fiches des entraîneurs et compte leurs chevaux en base.
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using CoursesBO;

namespace CoursesDAL
{
    /// EntraineurDepot : implémente l'interface IEntraineurDepot
    /// Cette classe contient TOUTES les opérations SQL pour les entraîneurs
    public class EntraineurDepot : IEntraineurDepot
    {
        private ConnexionSql db;

        public EntraineurDepot()
        {
            // On lit la chaîne de connexion depuis App.config
            var cfg = ConfigurationManager.ConnectionStrings["Courses"];
            if (cfg == null)
                throw new Exception("Connexion 'Courses' non trouvée dans App.config");

            // Créer la fabrique de connexions
            db = new ConnexionSql(cfg.ConnectionString);
        }

        /// Récupère la liste de TOUS les entraîneurs avec le nombre de chevaux
        public List<LigneEntraineur> Lister()
        {
            // Liste qui contiendra tous les entraîneurs
            List<LigneEntraineur> entraineurs = new List<LigneEntraineur>();

            // Le nom et le prénom viennent d'individu, la localisation vient d'entraineur.
            // Le LEFT JOIN conserve aussi les entraîneurs qui n'ont aucun cheval.
            string requete = @"
                SELECT e.id_entraineur AS Id,
                       i.nom_individu AS Nom,
                       i.prenom_individu AS Prenom,
                       e.localisation_entraineur AS Localisation,
                       COUNT(c.id_cheval) AS NbChevaux
                FROM dbo.entraineur e
                JOIN dbo.individu i ON i.id_individu = e.id_entraineur
                LEFT JOIN dbo.cheval c ON c.id_entraineur = e.id_entraineur
                GROUP BY e.id_entraineur, i.nom_individu, i.prenom_individu, e.localisation_entraineur
                ORDER BY i.nom_individu, i.prenom_individu";

            try
            {
                // Ouvrir une connexion SQL
                using (SqlConnection cn = db.Ouvrir())
                // Créer une commande SQL
                using (SqlCommand cmd = cn.CreateCommand())
                {
                    // Affecter la requête à la commande
                    cmd.CommandText = requete;

                    // Exécuter la requête et récupérer les résultats ligne par ligne
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        // Tant qu'il y a une ligne à lire
                        while (reader.Read())
                        {
                            // Créer un nouvel objet LigneEntraineur
                            LigneEntraineur ligne = new LigneEntraineur
                            {
                                Id = (int)reader["Id"],
                                Nom = reader["Nom"].ToString(),
                                Prenom = reader["Prenom"].ToString(),
                                Localisation = reader["Localisation"].ToString(),
                                // COUNT(c.id_cheval) ignore les identifiants NULL et donne donc 0 pour un entraîneur sans cheval.
                                NbChevaux = (int)reader["NbChevaux"]
                            };

                            entraineurs.Add(ligne);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                // Si erreur SQL : lever une exception avec un message explicite
                throw new Exception("Erreur SQL lors de la lecture des entraîneurs: " + ex.Message);
            }

            return entraineurs;
        }


        /// Récupère les détails COMPLETS d'un entraîneur
        public Entraineur Lire(int id)
        {
            Entraineur entraineur = null;

            // Requête pour récupérer TOUTES les colonnes de l'entraîneur
            string requete = @"
                SELECT e.id_entraineur AS Id,
                       i.civilite_individu AS Civilite,
                       i.nom_individu AS Nom,
                       i.prenom_individu AS Prenom,
                       i.date_naissance_individu AS DateNaissance,
                       e.localisation_entraineur AS Localisation
                FROM dbo.entraineur e
                JOIN dbo.individu i ON i.id_individu = e.id_entraineur
                WHERE e.id_entraineur = @id";

            try
            {
                using (SqlConnection cn = db.Ouvrir())
                using (SqlCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText = requete;

                    // Paramètre @id = la valeur passée en argument
                    // SqlDbType.Int = type entier
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        // S'il y a un résultat
                        if (reader.Read())
                        {
                            entraineur = new Entraineur
                            {
                                Id = (int)reader["Id"],
                                // TrimEnd() supprime les espaces à droite
                                // La civilité est nchar(5), donc peut avoir des espaces de padding
                                Civilite = reader["Civilite"].ToString().TrimEnd(),
                                Nom = reader["Nom"].ToString(),
                                Prenom = reader["Prenom"].ToString(),
                                // Vérifier si la colonne est NULL avant de caster
                                Naissance = reader["DateNaissance"] != DBNull.Value
                                    ? (DateTime)reader["DateNaissance"]
                                    : DateTime.MinValue,
                                Localisation = reader["Localisation"].ToString()
                            };
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Erreur SQL lors de la lecture de l'entraîneur: " + ex.Message);
            }

            return entraineur;
        }


        /// Ajoute un nouvel entraîneur EN UNE SEULE TRANSACTION :
        /// - ÉTAPE 1 : Insérer la personne dans dbo.individu
        /// - ÉTAPE 2 : Insérer l'entraîneur dans dbo.entraineur
        /// Retourne l'ID du nouvel entraîneur
        public int Ajouter(Entraineur entraineur)
        {
            SqlConnection cn = null;
            SqlTransaction transaction = null;
            int idNouveau = -1;

            try
            {
                // Ouvrir une connexion
                cn = db.Ouvrir();

                transaction = cn.BeginTransaction();

                // ===== ÉTAPE 1 : Insérer la personne dans dbo.individu =====
                string requete1 = @"
                    INSERT INTO dbo.individu
                        (nom_individu, prenom_individu, date_naissance_individu, civilite_individu)
                    OUTPUT INSERTED.id_individu
                    VALUES (@nom, @prenom, @date, @civilite)";

                using (SqlCommand cmd1 = cn.CreateCommand())
                {
                    // Affecter la transaction à cette commande
                    cmd1.Transaction = transaction;
                    cmd1.CommandText = requete1;

                    // Ajouter les paramètres pour éviter les injections SQL
                    cmd1.Parameters.AddWithValue("@nom", entraineur.Nom);
                    cmd1.Parameters.AddWithValue("@prenom", entraineur.Prenom);
                    cmd1.Parameters.AddWithValue("@date", entraineur.Naissance);

                    // La civilité est nchar(5) → utiliser SqlDbType.NChar
                    // Cela gère correctement le padding des espaces
                    SqlParameter paramCivilite = new SqlParameter("@civilite", SqlDbType.NChar, 5)
                    {
                        Value = entraineur.Civilite
                    };
                    cmd1.Parameters.Add(paramCivilite);

                    // ExecuteScalar() retourne la valeur OUTPUT (l'ID inséré)
                    // Cast en int pour récupérer l'identifiant généré
                    object result = cmd1.ExecuteScalar();
                    if (result != null)
                    {
                        idNouveau = (int)result;
                    }
                    else
                    {
                        throw new Exception("Impossible de récupérer l'ID de la nouvelle personne");
                    }
                }

                // ===== ÉTAPE 2 : Insérer l'entraîneur dans dbo.entraineur =====
                string requete2 = @"
                    INSERT INTO dbo.entraineur (id_entraineur, localisation_entraineur)
                    VALUES (@id, @lieu)";

                using (SqlCommand cmd2 = cn.CreateCommand())
                {
                    // Affecter la MÊME transaction
                    cmd2.Transaction = transaction;
                    cmd2.CommandText = requete2;

                    // Utiliser l'ID généré à l'étape 1
                    cmd2.Parameters.AddWithValue("@id", idNouveau);
                    cmd2.Parameters.AddWithValue("@lieu", entraineur.Localisation);

                    // ExecuteNonQuery() pour une insertion sans retour de données
                    cmd2.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch (SqlException ex)
            {
                if (transaction != null)
                    transaction.Rollback();

                throw new Exception("Erreur lors de l'ajout de l'entraîneur: " + ex.Message);
            }
            finally
            {
                // Nettoyer les ressources
                if (transaction != null)
                    transaction.Dispose();
                if (cn != null)
                    cn.Dispose();
            }

            return idNouveau;
        }


        /// Modifie les informations d'un entraîneur EN UNE SEULE TRANSACTION :
        /// - ÉTAPE 1 : Mettre à jour la personne dans dbo.individu
        /// - ÉTAPE 2 : Mettre à jour l'entraîneur dans dbo.entraineur
        public void Modifier(Entraineur entraineur)
        {
            SqlConnection cn = null;
            SqlTransaction transaction = null;

            try
            {
                cn = db.Ouvrir();

                // ===== DÉMARRER UNE TRANSACTION =====
                transaction = cn.BeginTransaction();

                // ===== ÉTAPE 1 : Mettre à jour la personne =====
                string requete1 = @"
                    UPDATE dbo.individu
                    SET nom_individu = @nom,
                        prenom_individu = @prenom,
                        date_naissance_individu = @date,
                        civilite_individu = @civilite
                    WHERE id_individu = @id";

                using (SqlCommand cmd1 = cn.CreateCommand())
                {
                    cmd1.Transaction = transaction;
                    cmd1.CommandText = requete1;

                    cmd1.Parameters.AddWithValue("@id", entraineur.Id);
                    cmd1.Parameters.AddWithValue("@nom", entraineur.Nom);
                    cmd1.Parameters.AddWithValue("@prenom", entraineur.Prenom);
                    cmd1.Parameters.AddWithValue("@date", entraineur.Naissance);

                    SqlParameter paramCivilite = new SqlParameter("@civilite", SqlDbType.NChar, 5)
                    {
                        Value = entraineur.Civilite
                    };
                    cmd1.Parameters.Add(paramCivilite);

                    cmd1.ExecuteNonQuery();
                }

                // ===== ÉTAPE 2 : Mettre à jour l'entraîneur =====
                string requete2 = @"
                    UPDATE dbo.entraineur
                    SET localisation_entraineur = @lieu
                    WHERE id_entraineur = @id";

                using (SqlCommand cmd2 = cn.CreateCommand())
                {
                    cmd2.Transaction = transaction;
                    cmd2.CommandText = requete2;

                    cmd2.Parameters.AddWithValue("@id", entraineur.Id);
                    cmd2.Parameters.AddWithValue("@lieu", entraineur.Localisation);

                    cmd2.ExecuteNonQuery();
                }

                // ===== SUCCÈS : Valider =====
                transaction.Commit();
            }
            catch (SqlException ex)
            {
                // ===== ERREUR : Annuler =====
                if (transaction != null)
                    transaction.Rollback();

                throw new Exception("Erreur lors de la modification de l'entraîneur: " + ex.Message);
            }
            finally
            {
                if (transaction != null)
                    transaction.Dispose();
                if (cn != null)
                    cn.Dispose();
            }
        }


        /// Supprime un entraîneur (le rôle uniquement)
        public void Supprimer(int id)
        {
            try
            {
                using (SqlConnection cn = db.Ouvrir())
                using (SqlCommand cmd = cn.CreateCommand())
                {
                    // Supprimer UNIQUEMENT le rôle d'entraîneur, pas la personne
                    string requete = @"
                        DELETE FROM dbo.entraineur
                        WHERE id_entraineur = @id";

                    cmd.CommandText = requete;
                    cmd.Parameters.AddWithValue("@id", id);

                    // ExecuteNonQuery() retourne le nombre de lignes supprimées
                    int nbLignes = cmd.ExecuteNonQuery();

                    // Si 0 ligne supprimée = l'entraîneur n'existe pas
                    if (nbLignes == 0)
                    {
                        throw new Exception("Cet entraîneur n'existe pas");
                    }
                }
            }
            catch (SqlException ex)
            {
                // ===== GESTION DES ERREURS =====
                // Erreur 547 = violation de contrainte de clé étrangère
                // = un cheval référence cet entraîneur
                if (ex.Number == 547)
                {
                    throw new Exception(
                        "Impossible de supprimer cet entraîneur.\n" +
                        "Un ou plusieurs chevaux le référencent.\n" +
                        "Réaffectez d'abord ces chevaux à un autre entraîneur.");
                }
                else
                {
                    throw new Exception("Erreur lors de la suppression: " + ex.Message);
                }
            }
        }


        /// Utile pour vérifier avant une suppression
        /// Retourne le nombre de chevaux appartenant à cet entraîneur
        public int CompterChevaux(int idEntraineur)
        {
            try
            {
                using (SqlConnection cn = db.Ouvrir())
                using (SqlCommand cmd = cn.CreateCommand())
                {
                    string requete = @"
                        SELECT COUNT(*) FROM dbo.cheval
                        WHERE id_entraineur = @id";

                    cmd.CommandText = requete;
                    cmd.Parameters.AddWithValue("@id", idEntraineur);

                    return (int)cmd.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Erreur lors du comptage des chevaux: " + ex.Message);
            }
        }
    }
}
