using SGCP.BE;

namespace SGCP.BLL
{
    // Patrón Factory: crea la estrategia según el tipo de reporte
    public class ReportGeneratorFactory
    {
        public IReportGenerator Create(TipoReporte tipo)
        {
            switch (tipo)
            {
                case TipoReporte.Ventas: return new SalesReportGenerator();
                case TipoReporte.ProductosBajoStock: return new LowStockReportGenerator();
                case TipoReporte.ComprasPorProveedor: return new PurchasesBySupplierReportGenerator();
                case TipoReporte.VentasPorCategoria: return new SalesByCategoryReportGenerator();
                case TipoReporte.MovimientosStock: return new StockMovementsReportGenerator();
                case TipoReporte.ComprasPagosYSaldos: return new PaymentsReportGenerator();
                default: throw new ArgumentException("Tipo de reporte no válido.");
            }
        }
    }
}
