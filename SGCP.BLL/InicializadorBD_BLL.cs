using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public static class InicializadorBD_BLL
    {
        public const string BaseDesactualizada = "DESACTUALIZADA";

        public static ResultadoOperacion Inicializar()
        {
            try
            {
                if (!InicializadorBD_DAL.Inicializar())
                    return ResultadoOperacion.Error("La base de datos SGCP es de una versión anterior del sistema.", BaseDesactualizada);
                return ResultadoOperacion.Ok("Base de datos lista.");
            }
            catch (Exception ex)
            {
                return ResultadoOperacion.Error(MensajeConexion(ex));
            }
        }

        // Borra la base anterior y la vuelve a crear con los datos de ejemplo
        public static ResultadoOperacion Recrear()
        {
            try
            {
                InicializadorBD_DAL.Recrear();
                return ResultadoOperacion.Ok("La base de datos fue creada nuevamente.");
            }
            catch (Exception ex)
            {
                return ResultadoOperacion.Error(MensajeConexion(ex));
            }
        }

        private static string MensajeConexion(Exception ex)
        {
            string detalle = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            return "No se pudo conectar con SQL Server. Revise el archivo conexion.txt." + Environment.NewLine + Environment.NewLine + detalle;
        }
    }
}
