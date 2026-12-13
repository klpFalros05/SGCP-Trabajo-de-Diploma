namespace SGCP.BE
{
    public class FiltroReporte_BE
    {
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public Categoria_BE Categoria { get; set; }

        public bool ValidarFechas()
        {
            return FechaDesde.Date <= FechaHasta.Date;
        }
    }
}
