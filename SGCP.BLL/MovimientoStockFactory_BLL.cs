using SGCP.BE;

namespace SGCP.BLL
{
    // Patrón Factory: centraliza la creación de los movimientos de stock
    public class MovimientoStockFactory_BLL
    {
        public MovimientoStock CrearIngreso(DetalleRecepcion detalle, int stockResultante)
        {
            return new MovimientoStock(detalle.ObtenerProducto(), TipoMovimiento.Ingreso, detalle.CantidadRecibida, stockResultante, detalle);
        }

        public MovimientoStock CrearEgreso(DetalleVenta detalle, int stockResultante)
        {
            return new MovimientoStock(detalle.Producto, TipoMovimiento.Egreso, detalle.Cantidad, stockResultante, detalle);
        }
    }
}
