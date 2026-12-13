namespace SGCP.BE
{
    public class FiltroReporte_BE
    {
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public Categoria_BE Categoria { get; set; }
        public Producto_BE Producto { get; set; }
        public EstadoVenta_BE EstadoVenta { get; set; }

        public bool ValidarFechas()
        {
            return FechaDesde.Date <= FechaHasta.Date;
        }

        // Indica si se filtró por producto o por categoría
        public bool FiltraPorProductos()
        {
            return Producto != null || Categoria != null;
        }

        // Un detalle de venta cumple el filtro si coincide con el producto y la categoría elegidos.
        // Si no se eligió ninguno de los dos, todos los detalles cumplen.
        public bool IncluyeDetalle(DetalleVenta_BE detalle)
        {
            if (Producto != null && detalle.Producto.Id != Producto.Id)
                return false;
            if (Categoria != null && detalle.Producto.Categoria.Id != Categoria.Id)
                return false;
            return true;
        }

        public bool IncluyeVenta(Venta_BE venta)
        {
            if (FechaDesde.Date > venta.Fecha.Date || venta.Fecha.Date > FechaHasta.Date)
                return false;
            if (EstadoVenta != null && venta.EstadoVenta.Id != EstadoVenta.Id)
                return false;
            return venta.Detalles.Any(d => IncluyeDetalle(d));
        }
    }
}
