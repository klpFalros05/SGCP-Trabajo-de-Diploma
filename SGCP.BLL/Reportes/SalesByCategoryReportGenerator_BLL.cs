using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class SalesByCategoryReportGenerator_BLL : IReportGenerator_BLL
    {
        public ResultadoReporte_BE Generate(FiltroReporte_BE filtros)
        {
            List<Venta_BE> ventas;
            using (SGCPDbContext context = new SGCPDbContext())
                ventas = new RepositorioVenta_DAL(context).Consultar(filtros.FechaDesde, filtros.FechaHasta, null);

            List<DetalleVenta_BE> detalles = ventas.SelectMany(v => v.Detalles).ToList();
            ResultadoReporte_BE resultado = new ResultadoReporte_BE { Titulo = "Ventas por categoría", Tipo = TipoReporte.VentasPorCategoria, TipoGrafico = TipoGrafico.Torta };
            resultado.Tabla.Columns.Add("Categoría", typeof(string));
            resultado.Tabla.Columns.Add("Unidades", typeof(int));
            resultado.Tabla.Columns.Add("Monto vendido", typeof(decimal));
            resultado.Tabla.Columns.Add("Ganancia", typeof(decimal));

            foreach (var grupo in detalles.GroupBy(d => d.Producto.Categoria.Nombre).OrderByDescending(g => g.Sum(d => d.Subtotal)))
            {
                decimal monto = grupo.Sum(d => d.Subtotal);
                resultado.Tabla.Rows.Add(grupo.Key, grupo.Sum(d => d.Cantidad), monto, grupo.Sum(d => d.CalcularGanancia()));
                resultado.Etiquetas.Add(grupo.Key);
                resultado.Valores.Add(monto);
            }
            resultado.CantidadResultados = resultado.Tabla.Rows.Count;
            return resultado;
        }
    }
}
