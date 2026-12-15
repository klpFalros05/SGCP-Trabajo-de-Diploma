using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlProveedor_BLL
    {
        public List<Proveedor_BE> Listar(string texto, bool soloActivos)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioProveedor_DAL(context).Listar(texto, soloActivos);
        }

        private List<string> Validar(Proveedor_BE datos)
        {
            List<string> errores = new List<string>();
            if (string.IsNullOrWhiteSpace(datos.RazonSocial)) errores.Add("Ingrese la razón social.");
            if (string.IsNullOrWhiteSpace(datos.Cuit) || datos.Cuit.Trim().Length != 13 || datos.Cuit[2] != '-' || datos.Cuit[11] != '-')
                errores.Add("El CUIT debe tener el formato 30-12345678-9.");
            if (!string.IsNullOrWhiteSpace(datos.CorreoElectronico) && !datos.CorreoElectronico.Contains("@"))
                errores.Add("El correo electrónico no es válido.");
            if (string.IsNullOrWhiteSpace(datos.Telefono)) errores.Add("Ingrese el teléfono.");
            return errores;
        }

        private void CopiarDatos(Proveedor_BE origen, Proveedor_BE destino)
        {
            destino.RazonSocial = origen.RazonSocial.Trim();
            destino.Cuit = origen.Cuit.Trim();
            destino.Telefono = origen.Telefono;
            destino.CorreoElectronico = origen.CorreoElectronico;
            destino.Direccion = origen.Direccion;
            destino.Ciudad = origen.Ciudad;
            destino.Provincia = origen.Provincia;
            destino.NombreContacto = origen.NombreContacto;
            destino.Observaciones = origen.Observaciones;
        }

        public ResultadoOperacion Registrar(Proveedor_BE datos)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("PRV_AGREGAR"))
                return ResultadoOperacion.Error("No tiene permiso para agregar proveedores.");
            List<string> errores = Validar(datos);
            if (errores.Count > 0)
                return ResultadoOperacion.Error(errores);

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioProveedor_DAL repo = new RepositorioProveedor_DAL(context);
                if (repo.ExisteCuit(datos.Cuit.Trim(), 0))
                    return ResultadoOperacion.Error("Ya existe un proveedor con ese CUIT.");
                Proveedor_BE proveedor = new Proveedor_BE { Codigo = repo.GenerarCodigo(), Activo = true };
                CopiarDatos(datos, proveedor);
                repo.Agregar(proveedor);
                repo.Guardar();
                return ResultadoOperacion.Ok("El proveedor " + proveedor.Codigo + " fue registrado correctamente.");
            }
        }

        public ResultadoOperacion Modificar(Proveedor_BE datos)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("PRV_MODIFICAR"))
                return ResultadoOperacion.Error("No tiene permiso para modificar proveedores.");
            List<string> errores = Validar(datos);
            if (errores.Count > 0)
                return ResultadoOperacion.Error(errores);

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioProveedor_DAL repo = new RepositorioProveedor_DAL(context);
                Proveedor_BE proveedor = repo.ObtenerPorId(datos.Id);
                if (proveedor == null)
                    return ResultadoOperacion.Error("El proveedor no existe.");
                if (repo.ExisteCuit(datos.Cuit.Trim(), datos.Id))
                    return ResultadoOperacion.Error("Ya existe otro proveedor con ese CUIT.");
                CopiarDatos(datos, proveedor);
                repo.Guardar();
                return ResultadoOperacion.Ok("Los datos del proveedor fueron actualizados.");
            }
        }

        public ResultadoOperacion CambiarEstado(int idProveedor, bool activar)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("PRV_BAJA"))
                return ResultadoOperacion.Error("No tiene permiso para dar de baja o reactivar proveedores.");
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioProveedor_DAL repo = new RepositorioProveedor_DAL(context);
                Proveedor_BE proveedor = repo.ObtenerPorId(idProveedor);
                if (proveedor == null)
                    return ResultadoOperacion.Error("El proveedor no existe.");
                if (activar)
                    proveedor.Activo = true;
                else
                    proveedor.Desactivar();
                repo.Guardar();
                return ResultadoOperacion.Ok(activar ? "El proveedor fue activado." : "El proveedor fue desactivado. Sus órdenes de compra se conservan.");
            }
        }
    }
}
