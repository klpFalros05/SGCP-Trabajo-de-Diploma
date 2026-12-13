namespace SGCP.BE
{
    public class DetalleRecepcion_BE
    {
        public int Id { get; set; }
        public RecepcionMercaderia_BE Recepcion { get; set; }
        public ItemOrdenCompra_BE ItemOrdenCompra { get; set; }
        public int CantidadRecibida { get; set; }

        public Producto_BE ObtenerProducto()
        {
            return ItemOrdenCompra.Producto;
        }
    }
}
