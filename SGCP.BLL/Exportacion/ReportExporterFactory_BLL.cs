using SGCP.BE;

namespace SGCP.BLL
{
    public class ReportExporterFactory_BLL
    {
        public IReportExporter_BLL Create(FormatoExportacion formato)
        {
            if (formato == FormatoExportacion.PDF)
                return new PdfReportExporter_BLL();
            return new ExcelReportExporter_BLL();
        }
    }
}
