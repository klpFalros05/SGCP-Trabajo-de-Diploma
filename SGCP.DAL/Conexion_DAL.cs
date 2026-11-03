namespace SGCP.DAL
{
    public static class Conexion_DAL
    {
        private const string CadenaPorDefecto = @"Server=.\SQLEXPRESS;Database=SGCP;Trusted_Connection=True;TrustServerCertificate=True;";

        // La cadena se lee de conexion.txt para poder cambiar el servidor sin recompilar
        public static string ObtenerCadena()
        {
            string ruta = Path.Combine(AppContext.BaseDirectory, "conexion.txt");
            if (File.Exists(ruta))
            {
                string cadena = File.ReadAllText(ruta).Trim();
                if (cadena != "")
                    return cadena;
            }
            return CadenaPorDefecto;
        }
    }
}
