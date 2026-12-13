namespace SGCP.BE
{
    public class Pago_BE
    {
        public int Id { get; set; }
        public Venta_BE Venta { get; set; }
        public MedioPago_BE MedioPago { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }

        public bool EsValido(decimal saldoPendiente)
        {
            return Importe > 0 && Importe <= saldoPendiente;
        }
    }
}
