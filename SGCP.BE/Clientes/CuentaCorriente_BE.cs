namespace SGCP.BE
{
    public class CuentaCorriente_BE
    {
        public int Id { get; set; }
        public Cliente_BE Cliente { get; set; }
        public decimal SaldoActual { get; set; }
        // Control de concurrencia optimista: SQL Server lo cambia en cada modificación (rowversion)
        public byte[] Version { get; set; }
        public List<MovimientoCuenta_BE> Movimientos { get; set; } = new List<MovimientoCuenta_BE>();

        public void RegistrarDebito(Venta_BE venta)
        {
            SaldoActual += venta.Total;
            Movimientos.Add(new MovimientoCuenta_BE
            {
                Fecha = venta.Fecha,
                TipoMovimiento = "Débito",
                Importe = venta.Total,
                SaldoResultante = SaldoActual,
                Venta = venta
            });
        }

        public void RegistrarCredito(Pago_BE pago)
        {
            SaldoActual -= pago.Importe;
            Movimientos.Add(new MovimientoCuenta_BE
            {
                Fecha = pago.Fecha,
                TipoMovimiento = "Crédito",
                Importe = pago.Importe,
                SaldoResultante = SaldoActual,
                Pago = pago
            });
        }

        public decimal CalcularSaldo()
        {
            return SaldoActual;
        }
    }
}
