namespace SGCP.BE
{
    public class DetalleVenta_BE
    {
        public int Id { get; set; }
        public Venta_BE Venta { get; set; }
        public Producto_BE Producto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioVentaUnitario { get; set; }
        public decimal CostoUnitario { get; set; }
        public decimal Subtotal { get; set; }

        public decimal CalcularSubtotal()
        {
            Subtotal = Cantidad * PrecioVentaUnitario;
            return Subtotal;
        }

        public decimal CalcularGanancia()
        {
            return Cantidad * (PrecioVentaUnitario - CostoUnitario);
        }
    }
}
