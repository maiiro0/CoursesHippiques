using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoursesGUI
{
    internal static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Test de connexion à la base de données
            var cfg = System.Configuration.ConfigurationManager.ConnectionStrings["Courses"];
            var db = new CoursesDAL.ConnexionSql(cfg.ConnectionString);
            using (var cn = db.Ouvrir())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.cheval";
                System.Diagnostics.Debug.WriteLine(cmd.ExecuteScalar());
            }

            Application.Run(new Form1());
        }
    }
}
