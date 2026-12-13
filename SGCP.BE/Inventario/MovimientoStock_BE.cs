namespace SGCP.BE
{
    public class MovimientoStock_BE
    {
        public int Id { get; set; }
        public Producto_BE Producto { get; set; }
        public DateTime FechaHora { get; set; }
        public TipoMovimiento TipoMovimiento { get; set; }
        public int Cantidad { get; set; }
        public int StockResultante { get; set; }
        public DetalleRecepcion_BE DetalleRecepcion { get; set; }
        public DetalleVenta_BE DetalleVenta { get; set; }

        public MovimientoStock_BE()
        {
        }

        public MovimientoStock_BE(Producto_BE producto, TipoMovimiento tipo, int cantidad, int stockResultante, DetalleRecepcion_BE detalleRecepcion)
        {
            Producto = producto;
            TipoMovimiento = tipo;
            Cantidad = cantidad;
            StockResultante = stockResultante;
            DetalleRecepcion = detalleRecepcion;
            FechaHora = DateTime.Now;
        }

        public MovimientoStock_BE(Producto_BE producto, TipoMovimiento tipo, int cantidad, int stockResultante, DetalleVenta_BE detalleVenta)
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
