namespace SGCP.BE
{
    public class RecepcionMercaderia_BE
    {
        public int Id { get; set; }
        public OrdenCompra_BE OrdenCompra { get; set; }
        public DateTime FechaRecepcion { get; set; }
        public string NumeroComprobante { get; set; }
        public string Observaciones { get; set; }
        public List<DetalleRecepcion_BE> Detalles { get; set; } = new List<DetalleRecepcion_BE>();

        public RecepcionMercaderia_BE()
        {
        }

        public RecepcionMercaderia_BE(OrdenCompra_BE orden, DateTime fecha, string numeroComprobante, string observaciones)
        {
            OrdenCompra = orden;
            FechaRecepcion = fecha;
            NumeroComprobante = numeroComprobante;
            Observaciones = observaciones;
        }

        public DetalleRecepcion_BE AgregarDetalle(ItemOrdenCompra_BE item, int cantidad)
        {
            if (!ValidarDetalle(item, cantidad))
                return null;
            DetalleRecepcion_BE detalle = new DetalleRecepcion_BE { Recepcion = this, ItemOrdenCompra = item, CantidadRecibida = cantidad };
            Detalles.Add(detalle);
            return detalle;
        }

        private bool ValidarDetalle(ItemOrdenCompra_BE item, int cantidad)
        {
            return item != null && cantidad > 0;
        }

        public List<DetalleRecepcion_BE> ObtenerDetalles()
        {
            return Detalles;
        }
    }
}
