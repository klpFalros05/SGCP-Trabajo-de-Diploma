using SGCP.BE;

namespace SGCP.BLL
{
    public class CtrlReporte_BLL
    {
        private ReportGeneratorFactory_BLL fabricaReportes = new ReportGeneratorFactory_BLL();
        private ReportExporterFactory_BLL fabricaExportadores = new ReportExporterFactory_BLL();

        public ResultadoOperacion GenerarReporte(TipoReporte tipo, FiltroReporte_BE filtros)
        {
            SesionActual_BLL sesion = SesionActual_BLL.ObtenerInstancia();
            bool esBasico = tipo == TipoReporte.Ventas || tipo == TipoReporte.ProductosBajoStock;
            if (esBasico && !sesion.TienePermiso("REP_GENERAR"))
                return ResultadoOperacion.Error("No tiene permiso para generar reportes.");
            if (!esBasico && !sesion.TienePermiso("REP_AVANZADOS"))
                return ResultadoOperacion.Error("No tiene permiso para generar reportes avanzados.");
            if (!filtros.ValidarFechas())
                return ResultadoOperacion.Error("La fecha desde no puede ser posterior a la fecha hasta.");

            IReportGenerator_BLL generador = fabricaReportes.Create(tipo);
            ResultadoReporte_BE resultado = generador.Generate(filtros);
            if (!resultado.TieneResultados())
                return ResultadoOperacion.Error("No existen resultados para los filtros seleccionados.");
            return ResultadoOperacion.Ok("", resultado);
        }

        public ResultadoOperacion Exportar(ResultadoReporte_BE resultado, Image grafico, FormatoExportacion formato, string ruta)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("REP_GENERAR"))
                return ResultadoOperacion.Error("No tiene permiso para exportar reportes.");
            if (resultado == null || !resultado.TieneResultados())
                return ResultadoOperacion.Error("Primero genere un reporte con resultados.");
            try
            {
                IReportExporter_BLL exportador = fabricaExportadores.Create(formato);
                if (!exportador.Export(resultado, grafico, ruta))
                {
                    if (formato == FormatoExportacion.PDF)
                        return ResultadoOperacion.Error("No se encontró la impresora \"Microsoft Print to PDF\" en esta computadora." + Environment.NewLine + "Se puede activar en Windows desde \"Activar o desactivar las características de Windows\", o exportar a Excel.");
                    return ResultadoOperacion.Error("No se pudo generar el archivo.");
                }
                return ResultadoOperacion.Ok("El reporte fue exportado correctamente.");
            }
            catch (Exception ex)
            {
                return ResultadoOperacion.Error("No se pudo exportar el reporte: " + ex.Message);
            }
        }
    }
}
