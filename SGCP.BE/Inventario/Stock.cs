namespace SGCP.BE
{
    public class Stock
    {
        public int Id { get; set; }
        public Producto Producto { get; set; }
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
