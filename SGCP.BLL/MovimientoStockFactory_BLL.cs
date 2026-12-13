using SGCP.BE;

namespace SGCP.BLL
{
    // Patrón Factory: centraliza la creación de los movimientos de stock
    public class MovimientoStockFactory_BLL
    {
        public MovimientoStock_BE CrearIngreso(DetalleRecepcion_BE detalle, int stockResultante)
        {
            return new MovimientoStock_BE(detalle.ObtenerProducto(), TipoMovimiento.Ingreso, detalle.CantidadRecibida, stockResultante, detalle);
        }

        public MovimientoStock_BE CrearEgreso(DetalleVenta_BE detalle, int stockResultante)
        {
            return new MovimientoStock_BE(detalle.Producto, TipoMovimiento.Egreso, detalle.Cantidad, stockResultante, detalle);
        }
    }
}
