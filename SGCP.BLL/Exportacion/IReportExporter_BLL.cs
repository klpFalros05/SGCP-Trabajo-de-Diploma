using SGCP.BE;

namespace SGCP.BLL
{
    // Patrón Strategy: cada formato exporta el reporte a su manera
    public interface IReportExporter_BLL
    {
        bool Export(ResultadoReporte_BE resultado, Image grafico, string ruta);
    }
}
