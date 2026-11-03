namespace SGCP.BE
{
    public class Venta
    {
        public int Id { get; set; }
        public string NumeroVenta { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string MetodoPago { get; set; }
        public decimal ImporteAbonado { get; set; }
        public decimal SaldoPendiente { get; set; }
        public Cliente Cliente { get; set; }
        public EstadoVenta EstadoVenta { get; set; }
        public EstadoPago EstadoPago { get; set; }
        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
        public List<Pago> Pagos { get; set; } = new List<Pago>();

        public void AgregarDetalle(DetalleVenta detalle)
        {
            detalle.Venta = this;
            Detalles.Add(detalle);
        }

        public decimal CalcularTotal()
        {
            Total = Detalles.Sum(d => d.Subtotal);
            return Total;
        }

        public void AplicarPago(decimal importe)
        {
            ImporteAbonado += importe;
            RecalcularSaldoPendiente();
        }

        public decimal RecalcularSaldoPendiente()
        {
            SaldoPendiente = Total - ImporteAbonado;
            return SaldoPendiente;
        }

        public void ActualizarEstadoPago(EstadoPago estado)
        {
            EstadoPago = estado;
        }
    }
}
