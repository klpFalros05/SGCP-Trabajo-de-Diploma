namespace SGCP.BE
{
    public class RecepcionMercaderia
    {
        public int Id { get; set; }
        public OrdenCompra OrdenCompra { get; set; }
        public DateTime FechaRecepcion { get; set; }
        public string NumeroComprobante { get; set; }
        public string Observaciones { get; set; }
        public List<DetalleRecepcion> Detalles { get; set; } = new List<DetalleRecepcion>();

        public RecepcionMercaderia()
        {
        }

        public RecepcionMercaderia(OrdenCompra orden, DateTime fecha, string numeroComprobante, string observaciones)
        {
            OrdenCompra = orden;
            FechaRecepcion = fecha;
            NumeroComprobante = numeroComprobante;
            Observaciones = observaciones;
        }

        public DetalleRecepcion AgregarDetalle(ItemOrdenCompra item, int cantidad)
        {
            if (!ValidarDetalle(item, cantidad))
                return null;
            DetalleRecepcion detalle = new DetalleRecepcion { Recepcion = this, ItemOrdenCompra = item, CantidadRecibida = cantidad };
            Detalles.Add(detalle);
            return detalle;
        }

        private bool ValidarDetalle(ItemOrdenCompra item, int cantidad)
        {
            return item != null && cantidad > 0;
        }

        public List<DetalleRecepcion> ObtenerDetalles()
        {
            return Detalles;
        }
    }
}
