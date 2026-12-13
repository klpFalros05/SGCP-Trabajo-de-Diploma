using SGCP.BE;

namespace SGCP.BLL
{
    // Patrón Factory: crea la estrategia según el tipo de reporte
    public class ReportGeneratorFactory_BLL
    {
        public IReportGenerator_BLL Create(TipoReporte tipo)
        {
            switch (tipo)
            {
                case TipoReporte.Ventas: return new SalesReportGenerator_BLL();
                case TipoReporte.ProductosBajoStock: return new LowStockReportGenerator_BLL();
                case TipoReporte.ComprasPorProveedor: return new PurchasesBySupplierReportGenerator_BLL();
                case TipoReporte.VentasPorCategoria: return new SalesByCategoryReportGenerator_BLL();
                case TipoReporte.MovimientosStock: return new StockMovementsReportGenerator_BLL();
                case TipoReporte.ComprasPagosYSaldos: return new PaymentsReportGenerator_BLL();
                default: throw new ArgumentException("Tipo de reporte no válido.");
            }
        }
    }
}
