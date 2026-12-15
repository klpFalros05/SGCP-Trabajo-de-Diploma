using System.Data;
using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlAuditoria_BLL
    {
        private ResultadoOperacion Validar(FiltroAuditoria_BE filtro, string permiso)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso(permiso))
                return ResultadoOperacion.Error("No tiene permiso para consultar esta auditoría.");
            if (!filtro.ValidarFechas())
                return ResultadoOperacion.Error("La fecha desde no puede ser posterior a la fecha hasta.");
            return null;
        }

        public ResultadoOperacion ConsultarSesiones(FiltroAuditoria_BE filtro)
        {
            ResultadoOperacion error = Validar(filtro, "AUD_SESIONES");
            if (error != null)
                return error;
            using (SGCPDbContext context = new SGCPDbContext())
            {
                List<AuditoriaSesion_BE> registros = new RepositorioAuditoria_DAL(context).ConsultarSesiones(filtro);
                if (registros.Count == 0)
                    return ResultadoOperacion.Error("No hay registros para los filtros seleccionados.");
                return ResultadoOperacion.Ok("", registros);
            }
        }

        // Resumen por usuario: inicios exitosos, intentos fallidos, rechazos y último acceso
        public DataTable ResumirSesiones(List<AuditoriaSesion_BE> registros)
        {
            DataTable tabla = new DataTable();
            tabla.Columns.Add("Usuario", typeof(string));
            tabla.Columns.Add("Inicios exitosos", typeof(int));
            tabla.Columns.Add("Intentos fallidos", typeof(int));
            tabla.Columns.Add("Rechazados", typeof(int));
            tabla.Columns.Add("Cierres de sesión", typeof(int));
            tabla.Columns.Add("Último acceso", typeof(DateTime));
            foreach (var grupo in registros.GroupBy(r => r.NombreUsuario).OrderBy(g => g.Key))
            {
                List<AuditoriaSesion_BE> exitosos = grupo.Where(r => r.EsExitoso()).ToList();
                DataRow fila = tabla.NewRow();
                fila["Usuario"] = grupo.Key;
                fila["Inicios exitosos"] = exitosos.Count;
                fila["Intentos fallidos"] = grupo.Count(r => r.Tipo == "LOGIN_FALLIDO");
                fila["Rechazados"] = grupo.Count(r => r.Tipo == "LOGIN_RECHAZADO");
                fila["Cierres de sesión"] = grupo.Count(r => r.Tipo == "LOGOUT");
                if (exitosos.Count > 0)
                    fila["Último acceso"] = exitosos.Max(r => r.FechaHora);
                tabla.Rows.Add(fila);
            }
            return tabla;
        }

        public ResultadoOperacion ConsultarProductos(FiltroAuditoria_BE filtro)
        {
            ResultadoOperacion error = Validar(filtro, "AUD_PRODUCTOS");
            if (error != null)
                return error;
            using (SGCPDbContext context = new SGCPDbContext())
            {
                List<AuditoriaProducto_BE> registros = new RepositorioAuditoria_DAL(context).ConsultarProductos(filtro);
                if (registros.Count == 0)
                    return ResultadoOperacion.Error("No hay registros para los filtros seleccionados.");
                return ResultadoOperacion.Ok("", registros);
            }
        }

        public ResultadoOperacion ConsultarPagos(FiltroAuditoria_BE filtro)
        {
            ResultadoOperacion error = Validar(filtro, "AUD_PAGOS");
            if (error != null)
                return error;
            using (SGCPDbContext context = new SGCPDbContext())
            {
                List<AuditoriaPago_BE> registros = new RepositorioAuditoria_DAL(context).ConsultarPagos(filtro);
                if (registros.Count == 0)
                    return ResultadoOperacion.Error("No hay registros para los filtros seleccionados.");
                return ResultadoOperacion.Ok("", registros);
            }
        }

        // Línea de tiempo completa de un producto, desde su alta hasta hoy
        public ResultadoOperacion ObtenerHistorialProducto(int idProducto)
        {
            FiltroAuditoria_BE filtro = new FiltroAuditoria_BE { FechaDesde = new DateTime(2000, 1, 1), FechaHasta = DateTime.Today, IdProducto = idProducto };
            return ConsultarProductos(filtro);
        }

        public List<Producto_BE> ListarProductos()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioProducto_DAL(context).Listar("");
        }
    }
}
