namespace SGCP.BE
{
    public class Stock_BE
    {
        public int Id { get; set; }
        public Producto_BE Producto { get; set; }
        public int CantidadDisponible { get; set; }
        public int StockMinimo { get; set; }

        public bool TieneBajoStock()
        {
            return CantidadDisponible <= StockMinimo;
        }

        public int AumentarCantidad(int cantidad)
        {
            CantidadDisponible += cantidad;
            return CantidadDisponible;
        }

        public int DisminuirCantidad(int cantidad)
        {
            CantidadDisponible -= cantidad;
            return CantidadDisponible;
        }
    }
}
