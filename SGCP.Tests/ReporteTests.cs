using SGCP.BE;
using SGCP.BLL;

namespace SGCP.Tests
{
    // Prueban las validaciones de CtrlReporte_BLL.GenerarReporte que se hacen antes de consultar la base
    [TestClass]
    public class ReporteTests
    {
        private void IniciarSesionCon(params string[] codigos)
        {
            List<Accion_BE> permisos = codigos.Select(c => new Accion_BE { Codigo = c, Nombre = c }).ToList();
            SesionActual_BLL.ObtenerInstancia().Iniciar(new Usuario_BE { NombreUsuario = "prueba" }, permisos, null);
        }

        private FiltroReporte_BE Filtro(int diasDesde, int diasHasta)
        {
            return new FiltroReporte_BE { FechaDesde = DateTime.Today.AddDays(diasDesde), FechaHasta = DateTime.Today.AddDays(diasHasta) };
        }

        [TestCleanup]
        public void CerrarSesion()
        {
            SesionActual_BLL.ObtenerInstancia().Cerrar();
        }

        [TestMethod]
        public void GenerarReporte_BasicoSinPermisoEsRechazado()
        {
            IniciarSesionCon("PRO_CONSULTAR");
            ResultadoOperacion resultado = new CtrlReporte_BLL().GenerarReporte(TipoReporte.Ventas, Filtro(-30, 0));
            Assert.IsFalse(resultado.Exitoso);
            StringAssert.Contains(resultado.MensajeCompleto(), "No tiene permiso para generar reportes.");
        }

        [TestMethod]
        public void GenerarReporte_AvanzadoSinPermisoEsRechazado()
        {
            IniciarSesionCon("REP_GENERAR");
            ResultadoOperacion resultado = new CtrlReporte_BLL().GenerarReporte(TipoReporte.ComprasPorProveedor, Filtro(-30, 0));
            Assert.IsFalse(resultado.Exitoso);
            StringAssert.Contains(resultado.MensajeCompleto(), "reportes avanzados");
        }

        [TestMethod]
        public void GenerarReporte_RechazaFechaDesdePosteriorAHasta()
        {
            IniciarSesionCon("REP_GENERAR");
            ResultadoOperacion resultado = new CtrlReporte_BLL().GenerarReporte(TipoReporte.Ventas, Filtro(0, -5));
            Assert.IsFalse(resultado.Exitoso);
            StringAssert.Contains(resultado.MensajeCompleto(), "La fecha desde no puede ser posterior");
        }

        [TestMethod]
        public void Fabrica_CreaLaEstrategiaDeCadaReporte()
        {
            ReportGeneratorFactory_BLL fabrica = new ReportGeneratorFactory_BLL();
            Assert.IsInstanceOfType(fabrica.Create(TipoReporte.Ventas), typeof(SalesReportGenerator_BLL));
            Assert.IsInstanceOfType(fabrica.Create(TipoReporte.ProductosBajoStock), typeof(LowStockReportGenerator_BLL));
            Assert.IsInstanceOfType(fabrica.Create(TipoReporte.ComprasPagosYSaldos), typeof(PaymentsReportGenerator_BLL));
        }

        [TestMethod]
        public void FabricaExportadores_DevuelveExcelOPdf()
        {
            ReportExporterFactory_BLL fabrica = new ReportExporterFactory_BLL();
            Assert.IsInstanceOfType(fabrica.Create(FormatoExportacion.PDF), typeof(PdfReportExporter_BLL));
            Assert.IsInstanceOfType(fabrica.Create(FormatoExportacion.Excel), typeof(ExcelReportExporter_BLL));
        }
    }
}
