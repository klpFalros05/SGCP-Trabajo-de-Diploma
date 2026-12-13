using System.Data;

namespace SGCP.BE
{
    public class ResultadoReporte_BE
    {
        public string Titulo { get; set; }
        public DateTime FechaGeneracion { get; set; } = DateTime.Now;
        public TipoReporte Tipo { get; set; }
        public TipoGrafico TipoGrafico { get; set; }
        public DataTable Tabla { get; set; } = new DataTable();
        public List<string> Etiquetas { get; set; } = new List<string>();
        public List<decimal> Valores { get; set; } = new List<decimal>();
        public int CantidadResultados { get; set; }

        public bool TieneResultados()
        {
            return CantidadResultados > 0;
        }
    }
}
