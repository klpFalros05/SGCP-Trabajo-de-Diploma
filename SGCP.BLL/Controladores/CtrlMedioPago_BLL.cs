using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlMedioPago_BLL
    {
        public List<MedioPago_BE> Listar()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioMedioPago_DAL(context).Listar();
        }

        public ResultadoOperacion Guardar(MedioPago_BE datos)
        {
            string permiso = datos.Id == 0 ? "MPA_AGREGAR" : "MPA_MODIFICAR";
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso(permiso))
                return ResultadoOperacion.Error(datos.Id == 0 ? "No tiene permiso para agregar medios de pago." : "No tiene permiso para modificar medios de pago.");
            if (string.IsNullOrWhiteSpace(datos.Nombre))
                return ResultadoOperacion.Error("Ingrese el nombre del medio de pago.");

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioMedioPago_DAL repo = new RepositorioMedioPago_DAL(context);
                if (repo.ExisteNombre(datos.Nombre.Trim(), datos.Id))
                    return ResultadoOperacion.Error("Ya existe un medio de pago con ese nombre.");
                MedioPago_BE medio = datos.Id == 0 ? new MedioPago_BE { Activo = true } : repo.ObtenerPorId(datos.Id);
                if (medio == null)
                    return ResultadoOperacion.Error("El medio de pago no existe.");
                medio.Nombre = datos.Nombre.Trim();
                if (datos.Id == 0)
                    repo.Agregar(medio);
                repo.Guardar();
                return ResultadoOperacion.Ok("El medio de pago fue guardado correctamente.");
            }
        }

        // Los medios de pago no se borran porque forman parte del historial de pagos
        public ResultadoOperacion CambiarEstado(int idMedio, bool activo)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("MPA_BAJA"))
                return ResultadoOperacion.Error("No tiene permiso para deshabilitar o habilitar medios de pago.");
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioMedioPago_DAL repo = new RepositorioMedioPago_DAL(context);
                MedioPago_BE medio = repo.ObtenerPorId(idMedio);
                if (medio == null)
                    return ResultadoOperacion.Error("El medio de pago no existe.");
                if (!activo && repo.Listar().Count(m => m.Activo) == 1 && medio.Activo)
                    return ResultadoOperacion.Error("Debe quedar al menos un medio de pago habilitado.");
                medio.Activo = activo;
                repo.Guardar();
                return ResultadoOperacion.Ok(activo ? "El medio de pago fue habilitado." : "El medio de pago fue deshabilitado. Los pagos anteriores se conservan.");
            }
        }
    }
}
