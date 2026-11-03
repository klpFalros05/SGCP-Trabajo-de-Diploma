namespace SGCP.BE
{
    public class MovimientoStock
    {
        public int Id { get; set; }
        public Producto Producto { get; set; }
        public DateTime FechaHora { get; set; }
        public TipoMovimiento TipoMovimiento { get; set; }
        public int Cantidad { get; set; }
        public int StockResultante { get; set; }
        public DetalleRecepcion DetalleRecepcion { get; set; }
        public DetalleVenta DetalleVenta { get; set; }

        public MovimientoStock()
        {
        }

        public MovimientoStock(Producto producto, TipoMovimiento tipo, int cantidad, int stockResultante, DetalleRecepcion detalleRecepcion)
        {
            Producto = producto;
            TipoMovimiento = tipo;
            Cantidad = cantidad;
            StockResultante = stockResultante;
            DetalleRecepcion = detalleRecepcion;
            FechaHora = DateTime.Now;
        }

        public MovimientoStock(Producto producto, TipoMovimiento tipo, int cantidad, int stockResultante, DetalleVenta detalleVenta)
        {
            Producto = producto;
            TipoMovimiento = tipo;
            Cantidad = cantidad;
            StockResultante = stockResultante;
            DetalleVenta = detalleVenta;
            FechaHora = DateTime.Now;
        }

        public bool EsIngreso()
        {
            return TipoMovimiento == TipoMovimiento.Ingreso;
        }

        public string ObtenerOrigen()
        {
            if (DetalleRecepcion != null && DetalleRecepcion.Recepcion != null)
                return "Recepción " + DetalleRecepcion.Recepcion.NumeroComprobante;
            if (DetalleVenta != null && DetalleVenta.Venta != null)
                return "Venta " + DetalleVenta.Venta.NumeroVenta;
            return "";
        }
    }
}
