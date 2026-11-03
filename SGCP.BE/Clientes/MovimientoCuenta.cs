namespace SGCP.BE
{
    public class MovimientoCuenta
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string TipoMovimiento { get; set; }
        public decimal Importe { get; set; }
        public decimal SaldoResultante { get; set; }
        public Venta Venta { get; set; }
        public Pago Pago { get; set; }
    }
}
