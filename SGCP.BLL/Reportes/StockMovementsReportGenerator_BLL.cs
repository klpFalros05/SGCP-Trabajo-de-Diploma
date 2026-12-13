using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class StockMovementsReportGenerator_BLL : IReportGenerator_BLL
    {
        public ResultadoReporte_BE Generate(FiltroReporte_BE filtros)
        {
            List<MovimientoStock_BE> movimientos;
            using (SGCPDbContext context = new SGCPDbContext())
                movimientos = new RepositorioMovimientoStock_DAL(context).Consultar(null, "Todos", filtros.FechaDesde, filtros.FechaHasta);

            if (filtros.Categoria != null)
                movimientos = movimientos.Where(m => m.Producto.Categoria.Id == filtros.Categoria.Id).ToList();

            ResultadoReporte_BE resultado = new ResultadoReporte_BE { Titulo = "Ingresos y egresos de stock", Tipo = TipoReporte.MovimientosStock, TipoGrafico = TipoGrafico.Torta };
            resultado.Tabla.Columns.Add("Producto", typeof(string));
            resultado.Tabla.Columns.Add("Ingresos", typeof(int));
            resultado.Tabla.Columns.Add("Egresos", typeof(int));
            resultado.Tabla.Columns.Add("Diferencia", typeof(int));

            foreach (var grupo in movimientos.GroupBy(m => m.Producto.Nombre).OrderBy(g => g.Key))
            {
                int ingresos = grupo.Where(m => m.EsIngreso()).Sum(m => m.Cantidad);
                int egresos = grupo.Where(m => !m.EsIngreso()).Sum(m => m.Cantidad);
                resultado.Tabla.Rows.Add(grupo.Key, ingresos, egresos, ingresos - egresos);
            }
            resultado.Etiquetas.Add("Ingresos");
            resultado.Valores.Add(movimientos.Where(m => m.EsIngreso()).Sum(m => m.Cantidad));
            resultado.Etiquetas.Add("Egresos");
            resultado.Valores.Add(movimientos.Where(m => !m.EsIngreso()).Sum(m => m.Cantidad));
            resultado.CantidadResultados = movimientos.Count;
            return resultado;
        }
    }
}
