using SGCP.BE;

namespace SGCP.BLL
{
    public class ReportExporterFactory
    {
        public IReportExporter Create(FormatoExportacion formato)
        {
            if (formato == FormatoExportacion.PDF)
                return new PdfReportExporter();
            return new ExcelReportExporter();
        }
    }
}
