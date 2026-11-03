using SGCP.BE;

namespace SGCP.BLL
{
    // Patrón Strategy: cada reporte implementa su propia forma de generarse
    public interface IReportGenerator
    {
        ResultadoReporte Generate(FiltroReporte filtros);
    }
}
