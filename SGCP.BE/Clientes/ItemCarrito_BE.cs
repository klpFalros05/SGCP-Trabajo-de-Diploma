namespace SGCP.BE
{
    public class ItemCarrito_BE
    {
        public int Id { get; set; }
        public Producto_BE Producto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }

        public decimal CalcularSubtotal()
        {
            Subtotal = Cantidad * PrecioUnitario;
            return Subtotal;
        }
    }
}
