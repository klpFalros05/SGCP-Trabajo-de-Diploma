using SGCP.BE;

namespace SGCP.BLL
{
    // Patrón Strategy: cada reporte implementa su propia forma de generarse
    public interface IReportGenerator_BLL
    {
        ResultadoReporte_BE Generate(FiltroReporte_BE filtros);
    }
}
