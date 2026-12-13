namespace SGCP.BE
{
    public class Carrito_BE
    {
        public int Id { get; set; }
        public Cliente_BE Cliente { get; set; }
        public DateTime FechaCreacion { get; set; }
        public decimal Total { get; set; }
        public List<ItemCarrito_BE> Items { get; set; } = new List<ItemCarrito_BE>();

        public void AgregarProducto(Producto_BE producto, int cantidad)
        {
            ItemCarrito_BE item = Items.FirstOrDefault(i => i.Producto.Id == producto.Id);
            if (item == null)
            {
                item = new ItemCarrito_BE { Producto = producto, Cantidad = 0, PrecioUnitario = producto.PrecioVentaActual };
                Items.Add(item);
            }
            item.Cantidad += cantidad;
            item.CalcularSubtotal();
            CalcularTotal();
        }

        public void ModificarCantidad(ItemCarrito_BE item, int cantidad)
        {
            item.Cantidad = cantidad;
            item.CalcularSubtotal();
            CalcularTotal();
        }

        public decimal CalcularTotal()
        {
            Total = Items.Sum(i => i.Subtotal);
            return Total;
        }

        public int CantidadProductos()
        {
            return Items.Sum(i => i.Cantidad);
        }
    }
}
