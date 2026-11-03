namespace SGCP.BE
{
    public class ItemCarrito
    {
        public int Id { get; set; }
        public Producto Producto { get; set; }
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
