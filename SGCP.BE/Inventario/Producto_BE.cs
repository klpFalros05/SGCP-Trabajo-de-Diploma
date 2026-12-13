namespace SGCP.BE
{
    public class Producto_BE
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal PrecioCostoActual { get; set; }
        public decimal PrecioVentaActual { get; set; }
        public Categoria_BE Categoria { get; set; }
        public EstadoProducto_BE EstadoProducto { get; set; }
        public Stock_BE Stock { get; set; }

        public bool EstaActivo()
        {
            return EstadoProducto != null && EstadoProducto.Codigo == "ACTIVO";
        }

        public bool TieneBajoStock()
        {
            return Stock != null && Stock.TieneBajoStock();
        }

        public Stock_BE ObtenerStock()
        {
            return Stock;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
