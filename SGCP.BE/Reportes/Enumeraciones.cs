namespace SGCP.BE
{
    public enum TipoReporte
    {
        Ventas,
        ProductosBajoStock,
        ComprasPorProveedor,
        VentasPorCategoria,
        MovimientosStock,
        ComprasPagosYSaldos
    }

    public enum TipoGrafico
    {
        Barras,
        Torta
    }

    public enum FormatoExportacion
    {
        PDF,
        Excel
    }
}
