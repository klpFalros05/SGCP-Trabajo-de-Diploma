using SGCP.BE;

namespace SGCP.BLL
{
    // Patrón Strategy: cada formato exporta el reporte a su manera
    public interface IReportExporter
    {
        bool Export(ResultadoReporte resultado, Image grafico, string ruta);
    }
}
