// Charge les choix de couleur, spécialité, propriétaire et entraîneur.
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoursesBO; // Référence la couche BO

namespace CoursesDAL
{
    public class ReferentielDepotSql : IReferentielDepot
    {
        private readonly ConnexionSql db;
        public ReferentielDepotSql(ConnexionSql db) { this.db = db; }

        public List<Choix> Couleurs()
        {
            return Lire("SELECT id_couleur, libelle_couleur FROM dbo.couleur ORDER BY libelle_couleur");
        }
        public List<Choix> Specialites()
        {
            return Lire("SELECT id_specialite, libelle_specialite FROM dbo.specialite ORDER BY libelle_specialite");
        }
        public List<Choix> Hippodromes()
        {
            return Lire("SELECT id_hyppodrome, libelle_hyppodrome FROM dbo.hyppodrome ORDER BY libelle_hyppodrome");
        }

        public List<Choix> Proprietaires()
        {
            return Lire("SELECT id_proprietaire, CONCAT(i.prenom_individu,' ',i.nom_individu) FROM dbo.proprietaire JOIN dbo.individu i ON i.id_individu= id_proprietaire ORDER BY i.nom_individu, i.prenom_individu");
        }
        public List<Choix> Entraineurs()
        {
            return Lire("SELECT id_entraineur, CONCAT(i.prenom_individu,' ',i.nom_individu) FROM dbo.entraineur JOIN dbo.individu i ON i.id_individu= id_entraineur ORDER BY i.nom_individu, i.prenom_individu");
        }
        public List<Choix> Jockeys()
        {
            return Lire("SELECT id_jockey, CONCAT(i.prenom_individu,' ',i.nom_individu) FROM dbo.jockey JOIN dbo.individu i ON i.id_individu= id_jockey ORDER BY i.nom_individu, i.prenom_individu");
        }

        private List<Choix> Lire(string sql)
        {
            List<Choix> lesChoix = new List<Choix>();
            using (SqlConnection cn = db.Ouvrir())
            using (SqlCommand cmd = cn.CreateCommand())
            {
                cmd.CommandText = sql;
                using (SqlDataReader monReader = cmd.ExecuteReader())
                {
                    while (monReader.Read())
                    {
                        Choix unChoix = new Choix();
                        unChoix.Id = monReader.GetInt32(0);
                        unChoix.Libelle = monReader.GetString(1);
                        lesChoix.Add(unChoix);
                    }
                }
            }
            return lesChoix;
        }
    }
}
