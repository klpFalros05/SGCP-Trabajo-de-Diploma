namespace SGCP.BE
{
    public class MovimientoCuenta_BE
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string TipoMovimiento { get; set; }
        public decimal Importe { get; set; }
        public decimal SaldoResultante { get; set; }
        public Venta_BE Venta { get; set; }
        public Pago_BE Pago { get; set; }
    }
}
