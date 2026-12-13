using System.Security.Cryptography;
using System.Text;

namespace SGCP.BLL
{
    public static class Encriptador_BLL
    {
        // Factor de trabajo de BCrypt: cada +1 duplica el tiempo de cálculo (12 ≈ 0,25 s)
        public const int FactorTrabajo = 12;
        // BCrypt solo usa los primeros 72 bytes de la clave; las más largas se rechazan para no truncarlas
        public const int MaximoBytesClave = 72;

        // Genera el hash BCrypt de la clave. El salt es aleatorio y queda guardado dentro del hash.
        public static string Hashear(string clave)
        {
            if (clave == null || Encoding.UTF8.GetByteCount(clave) > MaximoBytesClave)
                throw new ArgumentException("La contraseña no puede superar los " + MaximoBytesClave + " bytes.");
            return BCrypt.Net.BCrypt.HashPassword(clave, FactorTrabajo);
        }

        // Compara la clave escrita con el hash guardado.
        // Acepta también los hashes SHA-256 de versiones anteriores para poder migrarlos.
        public static bool Verificar(string clave, string hashGuardado)
        {
            if (string.IsNullOrEmpty(clave) || string.IsNullOrEmpty(hashGuardado))
                return false;
            if (Encoding.UTF8.GetByteCount(clave) > MaximoBytesClave)
                return false;
            if (EsHashAnterior(hashGuardado))
                return HashearSha256Anterior(clave) == hashGuardado.ToLower();
            try
            {
                return BCrypt.Net.BCrypt.Verify(clave, hashGuardado);
            }
            catch (Exception)
            {
                return false;   // el valor guardado no tiene formato de hash BCrypt
            }
        }

        // Los hashes de la versión anterior son SHA-256 en hexadecimal (64 caracteres)
        public static bool EsHashAnterior(string hash)
        {
            if (hash == null || hash.Length != 64)
                return false;
            foreach (char c in hash)
            {
                if (!Uri.IsHexDigit(c))
                    return false;
            }
            return true;
        }

        // Indica si después de un inicio de sesión correcto conviene volver a hashear la clave
        public static bool NecesitaActualizarse(string hash)
        {
            if (EsHashAnterior(hash))
                return true;
            try
            {
                return BCrypt.Net.BCrypt.PasswordNeedsRehash(hash, FactorTrabajo);
            }
            catch (Exception)
            {
                return true;    // formato desconocido: se vuelve a hashear
            }
        }

        // Solo se usa para verificar claves guardadas con la versión anterior; nunca para guardar claves nuevas
        private static string HashearSha256Anterior(string clave)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(clave));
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

        // Mínimo 8 caracteres, con al menos una letra y un número, y como máximo 72 bytes (límite de BCrypt)
        public static bool EsClaveSegura(string clave)
        {
            if (clave == null || clave.Length < 8)
                return false;
            if (Encoding.UTF8.GetByteCount(clave) > MaximoBytesClave)
                return false;
            return clave.Any(char.IsLetter) && clave.Any(char.IsDigit);
        }
    }
}
