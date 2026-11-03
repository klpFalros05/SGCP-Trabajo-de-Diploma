namespace SGCP.BE
{
    public class CuentaCorriente
    {
        public int Id { get; set; }
        public Cliente Cliente { get; set; }
        public decimal SaldoActual { get; set; }
        public List<MovimientoCuenta> Movimientos { get; set; } = new List<MovimientoCuenta>();

        public void RegistrarDebito(Venta venta)
        {
            SaldoActual += venta.Total;
            Movimientos.Add(new MovimientoCuenta
            {
                Fecha = venta.Fecha,
                TipoMovimiento = "Débito",
                Importe = venta.Total,
                SaldoResultante = SaldoActual,
                Venta = venta
            });
        }

        public void RegistrarCredito(Pago pago)
        {
            SaldoActual -= pago.Importe;
            Movimientos.Add(new MovimientoCuenta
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
