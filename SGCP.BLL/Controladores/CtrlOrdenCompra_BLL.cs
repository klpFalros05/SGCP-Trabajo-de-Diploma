using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlOrdenCompra_BLL
    {
        public List<EstadoOrdenCompra_BE> ListarEstados()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioOrdenCompra_DAL(context).ListarEstados();
        }

        public ResultadoOperacion RegistrarOrden(Proveedor_BE proveedor, string observaciones, List<ItemOrdenCompra_BE> items)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("ORC_REGISTRAR"))
                return ResultadoOperacion.Error("No tiene permiso para registrar órdenes de compra.");

            List<string> errores = new List<string>();
            if (proveedor == null) errores.Add("Seleccione un proveedor.");
            if (items.Count == 0) errores.Add("Agregue al menos un producto a la orden.");
            if (items.Any(i => i.CantidadSolicitada <= 0)) errores.Add("Las cantidades deben ser mayores a cero.");
            if (items.Any(i => i.PrecioCosto <= 0)) errores.Add("Los precios de costo deben ser mayores a cero.");
            if (items.GroupBy(i => i.Producto.Id).Any(g => g.Count() > 1)) errores.Add("Hay productos repetidos en la orden.");
            if (errores.Count > 0)
                return ResultadoOperacion.Error(errores);

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioOrdenCompra_DAL repoOrdenes = new RepositorioOrdenCompra_DAL(context);
                RepositorioProducto_DAL repoProductos = new RepositorioProducto_DAL(context);
                Proveedor_BE prov = new RepositorioProveedor_DAL(context).ObtenerPorId(proveedor.Id);
                if (prov == null || !prov.EstaActivo())
                    return ResultadoOperacion.Error("El proveedor seleccionado no está activo.");

                OrdenCompra_BE orden = new OrdenCompra_BE
                {
                    NumeroOrden = repoOrdenes.GenerarNumero(),
                    FechaEmision = DateTime.Now,
                    Observaciones = observaciones,
                    Proveedor = prov,
                    EstadoOrdenCompra = repoOrdenes.ObtenerEstado("PENDIENTE")
                };
                foreach (ItemOrdenCompra_BE item in items)
                    orden.AgregarItem(repoProductos.ObtenerPorId(item.Producto.Id), item.CantidadSolicitada, item.PrecioCosto);

                repoOrdenes.Agregar(orden);
                repoOrdenes.Guardar();
                return ResultadoOperacion.Ok("La orden " + orden.NumeroOrden + " fue registrada por un total de " + orden.Total.ToString("C2") + ".");
            }
        }

        public List<OrdenCompra_BE> ConsultarOrdenes(Proveedor_BE proveedor, EstadoOrdenCompra_BE estado, DateTime desde, DateTime hasta)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioOrdenCompra_DAL(context).Consultar(proveedor, estado, desde, hasta);
        }

        public OrdenCompra_BE ObtenerOrden(string numeroOrden)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioOrdenCompra_DAL(context).ObtenerOrdenConItems(numeroOrden);
        }

        public List<RecepcionMercaderia_BE> ListarRecepciones(OrdenCompra_BE orden)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioRecepcion_DAL(context).ListarPorOrden(orden);
        }

        public ResultadoOperacion CerrarOrden(string numeroOrden)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("ORC_CERRAR"))
                return ResultadoOperacion.Error("No tiene permiso para cerrar órdenes de compra.");
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioOrdenCompra_DAL repo = new RepositorioOrdenCompra_DAL(context);
                OrdenCompra_BE orden = repo.ObtenerOrdenConItems(numeroOrden);
                if (orden == null)
                    return ResultadoOperacion.Error("La orden no existe.");
                if (orden.EstadoOrdenCompra.EsCerrada())
                    return ResultadoOperacion.Error("La orden ya se encuentra cerrada.");
                orden.EstablecerEstado(repo.ObtenerEstado("CERRADA"));
                repo.Guardar();
                int faltantes = orden.Items.Sum(i => i.CantidadPendiente);
                return ResultadoOperacion.Ok("La orden fue cerrada." + (faltantes > 0 ? " Quedaron " + faltantes + " unidades sin recibir." : ""));
            }
        }
    }
}
