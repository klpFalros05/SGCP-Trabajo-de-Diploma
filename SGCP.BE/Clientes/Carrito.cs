namespace SGCP.BE
{
    public class Carrito
    {
        public int Id { get; set; }
        public Cliente Cliente { get; set; }
        public DateTime FechaCreacion { get; set; }
        public decimal Total { get; set; }
        public List<ItemCarrito> Items { get; set; } = new List<ItemCarrito>();

        public void AgregarProducto(Producto producto, int cantidad)
        {
            ItemCarrito item = Items.FirstOrDefault(i => i.Producto.Id == producto.Id);
            if (item == null)
            {
                item = new ItemCarrito { Producto = producto, Cantidad = 0, PrecioUnitario = producto.PrecioVentaActual };
                Items.Add(item);
            }
            item.Cantidad += cantidad;
            item.CalcularSubtotal();
            CalcularTotal();
        }

        public void ModificarCantidad(ItemCarrito item, int cantidad)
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
