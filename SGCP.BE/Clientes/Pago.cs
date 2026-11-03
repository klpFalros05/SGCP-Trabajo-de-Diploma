namespace SGCP.BE
{
    public class Pago
    {
        public int Id { get; set; }
        public Venta Venta { get; set; }
        public MedioPago MedioPago { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }

        public bool EsValido(decimal saldoPendiente)
        {
            return Importe > 0 && Importe <= saldoPendiente;
        }
    }
}
