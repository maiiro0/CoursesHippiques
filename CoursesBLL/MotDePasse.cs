using System.Security.Cryptography;
using CoursesBO;

namespace CoursesBLL
{
    public static class MotDePasse
    {
        public static bool Verifier(string secret, Compte compte)
        {
            // .NET prépare le calcul PBKDF2 avec les paramètres du compte.
            var calcul = new Rfc2898DeriveBytes(
                secret,
                compte.Sel,
                compte.Iterations,
                HashAlgorithmName.SHA256
            );

            byte[] empreinteCalculee;
            using (calcul)
            {
                empreinteCalculee = calcul.GetBytes(32);
            }

            // Récupérer l’empreinte enregistrée dans le compte.
            byte[] empreinteEnregistree = compte.Empreinte;

            if (empreinteCalculee.Length != empreinteEnregistree.Length)
            {
                return false;
            }

            // Comparer les deux empreintes, un octet à la fois.
            bool identiques = true;

            for (int i = 0; i < empreinteCalculee.Length; i++)
            {
                if (empreinteCalculee[i] != empreinteEnregistree[i])
                {
                    identiques = false;
                }
            }

            return identiques;
        }
    }
}
