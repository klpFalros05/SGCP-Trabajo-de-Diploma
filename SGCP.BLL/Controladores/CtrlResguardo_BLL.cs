using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlResguardo_BLL
    {
        public const string CarpetaPorDefecto = @"C:\SGCP\Backups\Completo";

        public ResultadoOperacion RealizarResguardo(string carpeta)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("BKP_GESTIONAR"))
                return ResultadoOperacion.Error("No tiene permiso para realizar resguardos.");
            if (string.IsNullOrWhiteSpace(carpeta))
                return ResultadoOperacion.Error("Ingrese la carpeta donde se guardará el resguardo.");
            try
            {
                Directory.CreateDirectory(carpeta);
                using (SGCPDbContext context = new SGCPDbContext())
                {
                    RepositorioResguardo_DAL repo = new RepositorioResguardo_DAL(context);
                    string archivo = Path.Combine(carpeta, repo.ObtenerNombreBase() + "_COMPLETO_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".bak");
                    repo.RealizarResguardoCompleto(archivo);
                    return ResultadoOperacion.Ok("Resguardo realizado y verificado correctamente." + Environment.NewLine + Environment.NewLine + "Archivo: " + archivo);
                }
            }
            catch (Exception ex)
            {
                string mensaje = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                if (mensaje.Contains("error 5") || mensaje.Contains("denied") || mensaje.Contains("denegado"))
                    mensaje += Environment.NewLine + Environment.NewLine + "El servicio de SQL Server no tiene permiso para escribir en esa carpeta. " +
                        "Use \"Carpeta de SQL Server\" o dé permiso a la carpeta (ver LEEME.txt).";
                return ResultadoOperacion.Error("No se pudo realizar el resguardo." + Environment.NewLine + mensaje);
            }
        }

        public string ObtenerCarpetaSqlServer()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioResguardo_DAL(context).ObtenerCarpetaPredeterminada();
        }

        public ResultadoOperacion ListarResguardos()
        {
            try
            {
                using (SGCPDbContext context = new SGCPDbContext())
                    return ResultadoOperacion.Ok("", new RepositorioResguardo_DAL(context).ListarResguardos());
            }
            catch (Exception ex)
            {
                return ResultadoOperacion.Error("No se pudo leer el historial de resguardos: " + ex.Message);
            }
        }
    }
}
