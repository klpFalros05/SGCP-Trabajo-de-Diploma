using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public static class InicializadorBD_BLL
    {
        public static ResultadoOperacion Inicializar()
        {
            try
            {
                InicializadorBD_DAL.Inicializar();
                return ResultadoOperacion.Ok("Base de datos lista.");
            }
            catch (Exception ex)
            {
                string detalle = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return ResultadoOperacion.Error("No se pudo conectar con SQL Server. Revise el archivo conexion.txt." + Environment.NewLine + Environment.NewLine + detalle);
            }
        }
    }
}
