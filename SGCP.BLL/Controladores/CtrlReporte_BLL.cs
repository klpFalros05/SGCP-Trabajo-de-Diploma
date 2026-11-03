using SGCP.BE;

namespace SGCP.BLL
{
    public class CtrlReporte_BLL
    {
        private ReportGeneratorFactory fabricaReportes = new ReportGeneratorFactory();
        private ReportExporterFactory fabricaExportadores = new ReportExporterFactory();

        public ResultadoOperacion GenerarReporte(TipoReporte tipo, FiltroReporte filtros)
        {
            SesionActual_BLL sesion = SesionActual_BLL.ObtenerInstancia();
            bool esBasico = tipo == TipoReporte.Ventas || tipo == TipoReporte.ProductosBajoStock;
            if (esBasico && !sesion.TienePermiso("REP_GENERAR"))
                return ResultadoOperacion.Error("No tiene permiso para generar reportes.");
            if (!esBasico && !sesion.TienePermiso("REP_AVANZADOS"))
                return ResultadoOperacion.Error("No tiene permiso para generar reportes avanzados.");
            if (!filtros.ValidarFechas())
                return ResultadoOperacion.Error("La fecha desde no puede ser posterior a la fecha hasta.");

            IReportGenerator generador = fabricaReportes.Create(tipo);
            ResultadoReporte resultado = generador.Generate(filtros);
            if (!resultado.TieneResultados())
                return ResultadoOperacion.Error("No existen resultados para los filtros seleccionados.");
            return ResultadoOperacion.Ok("", resultado);
        }

        public ResultadoOperacion Exportar(ResultadoReporte resultado, Image grafico, FormatoExportacion formato, string ruta)
        {
            try
            {
                IReportExporter exportador = fabricaExportadores.Create(formato);
                if (!exportador.Export(resultado, grafico, ruta))
                    return ResultadoOperacion.Error("No se encontró la impresora \"Microsoft Print to PDF\" en esta computadora.");
                return ResultadoOperacion.Ok("El reporte fue exportado correctamente.");
            }
            catch (Exception ex)
            {
                return ResultadoOperacion.Error("No se pudo exportar el reporte: " + ex.Message);
            }
        }
    }
}
