using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlRecepcion_BLL
    {
        private MovimientoStockFactory_BLL fabricaMovimientos = new MovimientoStockFactory_BLL();

        public ResultadoOperacion ObtenerOrdenesDisponibles()
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("REC_REGISTRAR"))
                return ResultadoOperacion.Error("No tiene permiso para registrar recepciones de mercadería.");
            using (SGCPDbContext context = new SGCPDbContext())
            {
                List<OrdenCompra_BE> ordenes = new RepositorioOrdenCompra_DAL(context).ListarOrdenesAbiertas();
                return ResultadoOperacion.Ok("", ordenes);
            }
        }

        public OrdenCompra_BE ObtenerDetalleOrden(string numeroOrden)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioOrdenCompra_DAL(context).ObtenerOrdenConItems(numeroOrden);
        }

        public ResultadoOperacion RegistrarRecepcion(DatosRecepcionDTO datosRecepcion)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("REC_REGISTRAR"))
                return ResultadoOperacion.Error("No tiene permiso para registrar recepciones de mercadería.");

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioOrdenCompra_DAL repositorioOrdenes = new RepositorioOrdenCompra_DAL(context);
                RepositorioRecepcion_DAL repositorioRecepciones = new RepositorioRecepcion_DAL(context);

                OrdenCompra_BE orden = repositorioOrdenes.ObtenerOrdenConItems(datosRecepcion.NumeroOrden);
                if (orden == null)
                    return ResultadoOperacion.Error("La orden de compra no existe.");

                ResultadoValidacion validacion = orden.ValidarRecepcion(datosRecepcion);
                if (!validacion.EsValido())
                    return ResultadoOperacion.Error(validacion.ObtenerErrores());

                RecepcionMercaderia_BE recepcion = new RecepcionMercaderia_BE(orden, datosRecepcion.FechaRecepcion, datosRecepcion.NumeroComprobante.Trim(), datosRecepcion.Observaciones);
                foreach (CantidadRecibidaDTO cantidad in datosRecepcion.Cantidades.Where(c => c.Cantidad > 0))
                {
                    ItemOrdenCompra_BE item = orden.BuscarItem(cantidad.Item.Id);
                    orden.RegistrarCantidadRecibida(item, cantidad.Cantidad);
                    recepcion.AgregarDetalle(item, cantidad.Cantidad);
                }

                if (orden.ExistenCantidadesPendientes())
                    orden.EstablecerEstado(repositorioOrdenes.ObtenerEstado("PARCIALMENTE_RECIBIDA"));
                else
                    orden.EstablecerEstado(repositorioOrdenes.ObtenerEstado("CERRADA"));

                List<MovimientoStock_BE> movimientos = new List<MovimientoStock_BE>();
                foreach (DetalleRecepcion_BE detalle in recepcion.ObtenerDetalles())
                {
                    Stock_BE stock = detalle.ObtenerProducto().ObtenerStock();
                    int stockResultante = stock.AumentarCantidad(detalle.CantidadRecibida);
                    movimientos.Add(fabricaMovimientos.CrearIngreso(detalle, stockResultante));
                }

                ResultadoGuardado resultado = repositorioRecepciones.GuardarRecepcion(recepcion, orden, movimientos);
                if (resultado == ResultadoGuardado.DatosDesactualizados)
                    return ResultadoOperacion.Error("Otro usuario modificó la orden o el stock de alguno de sus productos." + Environment.NewLine + "No se guardó ningún cambio: vuelva a consultar la orden e intente nuevamente.");
                if (resultado != ResultadoGuardado.Correcto)
                    return ResultadoOperacion.Error("No fue posible registrar la recepción. No se guardó ningún cambio.");

                string resumen = "Recepción registrada correctamente." + Environment.NewLine +
                                 "Orden: " + orden.NumeroOrden + " - Estado: " + orden.EstadoOrdenCompra.Nombre + Environment.NewLine +
                                 "Productos recibidos: " + recepcion.Detalles.Count + " - Unidades: " + recepcion.Detalles.Sum(d => d.CantidadRecibida);
                return ResultadoOperacion.Ok(resumen, recepcion);
            }
        }
    }
}
