using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using CoursesDAL;

namespace CoursesGUI
{
    /// Cette classe contient la méthode Main() qui s'exécute au démarrage
    /// = c'est le premier code qui s'exécute
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            try
            {
                // ===== TEST DE CONNEXION À LA BASE DE DONNÉES =====
                /// Elle s'exécute AVANT d'afficher le formulaire principal
                
                // 1. Lire la chaîne de connexion depuis App.config
                var cfg = ConfigurationManager.ConnectionStrings["Courses"];
                
                if (cfg == null)
                {
                    MessageBox.Show("Erreur : Clé 'Courses' non trouvée dans App.config", "Erreur de configuration");
                    return;
                }

                // 2. Créer la fabrique de connexions
                var db = new ConnexionSql(cfg.ConnectionString);
                
                // 3. Ouvrir une connexion et exécuter une requête de test
                using (var cn = db.Ouvrir()) 
                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM dbo.cheval";
                    System.Diagnostics.Debug.WriteLine("Nombre de chevaux: " + cmd.ExecuteScalar());
                }

                /// Application.Run(new Form1()) : affiche le formulaire principal
                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message + "\n\n" + ex.StackTrace, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
