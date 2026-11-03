namespace SGCP.BE
{
    public class DetalleRecepcion
    {
        public int Id { get; set; }
        public RecepcionMercaderia Recepcion { get; set; }
        public ItemOrdenCompra ItemOrdenCompra { get; set; }
        public int CantidadRecibida { get; set; }

        public Producto ObtenerProducto()
        {
            return ItemOrdenCompra.Producto;
        }
    }
}
