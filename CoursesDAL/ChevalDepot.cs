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

        public ChevalDepot()
        {
            var cfg = ConfigurationManager.ConnectionStrings["Courses"];
            if (cfg == null)
                throw new Exception("Connexion 'Courses' non trouvée dans App.config");

            db = new ConnexionSql(cfg.ConnectionString);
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

        // Ces quatre opérations du module chevaux restent à implémenter. La fiche entraîneur utilise la lecture en liste.
        public Cheval Lire(int id) { throw new NotImplementedException(); }
        public int Ajouter(Cheval cheval) { throw new NotImplementedException(); }
        public void Modifier(Cheval cheval) { throw new NotImplementedException(); }
        public void Supprimer(int id) { throw new NotImplementedException(); }
    }
}
