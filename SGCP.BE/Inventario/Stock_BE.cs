namespace SGCP.BE
{
    public class Stock_BE
    {
        public int Id { get; set; }
        public Producto_BE Producto { get; set; }
        public int CantidadDisponible { get; set; }
        public int StockMinimo { get; set; }
        // Control de concurrencia optimista: SQL Server lo cambia en cada modificación (rowversion)
        public byte[] Version { get; set; }

        public bool TieneBajoStock()
        {
            return CantidadDisponible <= StockMinimo;
        }

        // Indica si hay unidades suficientes para vender la cantidad pedida
        public bool TieneDisponible(int cantidad)
        {
            return cantidad <= CantidadDisponible;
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
