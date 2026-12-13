namespace SGCP.BE
{
    public class ItemOrdenCompra_BE
    {
        public int Id { get; set; }
        public Producto_BE Producto { get; set; }
        public int CantidadSolicitada { get; set; }
        public decimal PrecioCosto { get; set; }
        public decimal Subtotal { get; set; }
        public int CantidadRecibidaAcumulada { get; set; }
        public int CantidadPendiente { get; set; }

        public decimal CalcularSubtotal()
        {
            Subtotal = CantidadSolicitada * PrecioCosto;
            return Subtotal;
        }

        public void ActualizarCantidadAcumulada(int cantidad)
        {
            CantidadRecibidaAcumulada += cantidad;
        }

        public void RecalcularCantidadPendiente()
        {
            CantidadPendiente = CantidadSolicitada - CantidadRecibidaAcumulada;
        }

        public bool TienePendiente()
        {
            return CantidadPendiente > 0;
        }

        public bool PuedeRecibir(int cantidad)
        {
            return cantidad <= CantidadPendiente;
        }
    }
}
