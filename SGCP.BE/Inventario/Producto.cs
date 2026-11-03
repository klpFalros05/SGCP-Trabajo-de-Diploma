namespace SGCP.BE
{
    public class Producto
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal PrecioCostoActual { get; set; }
        public decimal PrecioVentaActual { get; set; }
        public Categoria Categoria { get; set; }
        public EstadoProducto EstadoProducto { get; set; }
        public Stock Stock { get; set; }

        public bool EstaActivo()
        {
            return EstadoProducto != null && EstadoProducto.Codigo == "ACTIVO";
        }

        public bool TieneBajoStock()
        {
            return Stock != null && Stock.TieneBajoStock();
        }

        public Stock ObtenerStock()
        {
            return Stock;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
