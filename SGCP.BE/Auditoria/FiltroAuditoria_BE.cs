namespace SGCP.BE
{
    public class FiltroAuditoria_BE
    {
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public string NombreUsuario { get; set; }
        public string TipoOperacion { get; set; }
        public int? IdProducto { get; set; }
        public string NumeroVenta { get; set; }

        public bool ValidarFechas()
        {
            return FechaDesde.Date <= FechaHasta.Date;
        }
    }
}
