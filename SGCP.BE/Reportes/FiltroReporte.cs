namespace SGCP.BE
{
    public class FiltroReporte
    {
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public Categoria Categoria { get; set; }

        public bool ValidarFechas()
        {
            return FechaDesde.Date <= FechaHasta.Date;
        }
    }
}
