using System.Security.Cryptography;
using System.Text;

namespace SGCP.BLL
{
    public static class Encriptador_BLL
    {
        public static string Hashear(string texto)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        // Clave temporal de 8 caracteres con letras y números
        public static string GenerarClaveTemporal()
        {
            const string letras = "abcdefghjkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ";
            const string numeros = "23456789";
            StringBuilder clave = new StringBuilder();
            for (int i = 0; i < 6; i++)
                clave.Append(letras[RandomNumberGenerator.GetInt32(letras.Length)]);
            for (int i = 0; i < 2; i++)
                clave.Append(numeros[RandomNumberGenerator.GetInt32(numeros.Length)]);
            return clave.ToString();
        }

        // Mínimo 8 caracteres, con al menos una letra y un número
        public static bool EsClaveSegura(string clave)
        {
            if (clave == null || clave.Length < 8)
                return false;
            return clave.Any(char.IsLetter) && clave.Any(char.IsDigit);
        }
    }
}
