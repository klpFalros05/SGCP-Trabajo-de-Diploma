namespace SGCP.BE
{
    public class Venta_BE
    {
        public int Id { get; set; }
        public string NumeroVenta { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string MetodoPago { get; set; }
        public decimal ImporteAbonado { get; set; }
        public decimal SaldoPendiente { get; set; }
        public Cliente_BE Cliente { get; set; }
        // Control de concurrencia optimista: SQL Server lo cambia en cada modificación (rowversion)
        public byte[] Version { get; set; }
        public EstadoVenta_BE EstadoVenta { get; set; }
        public EstadoPago_BE EstadoPago { get; set; }
        public List<DetalleVenta_BE> Detalles { get; set; } = new List<DetalleVenta_BE>();
        public List<Pago_BE> Pagos { get; set; } = new List<Pago_BE>();

        public void AgregarDetalle(DetalleVenta_BE detalle)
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

        public void ActualizarEstadoPago(EstadoPago_BE estado)
        {
            EstadoPago = estado;
        }
    }
}
