using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class SalesReportGenerator_BLL : IReportGenerator_BLL
    {
        public ResultadoReporte_BE Generate(FiltroReporte_BE filtros)
        {
            List<Venta_BE> ventas;
            using (SGCPDbContext context = new SGCPDbContext())
                ventas = new RepositorioVenta_DAL(context).Consultar(filtros.FechaDesde, filtros.FechaHasta, null);

            if (filtros.Categoria != null)
                ventas = ventas.Where(v => v.Detalles.Any(d => d.Producto.Categoria.Id == filtros.Categoria.Id)).ToList();

            ResultadoReporte_BE resultado = new ResultadoReporte_BE { Titulo = "Reporte de ventas", Tipo = TipoReporte.Ventas, TipoGrafico = TipoGrafico.Barras };
            resultado.Tabla.Columns.Add("Número", typeof(string));
            resultado.Tabla.Columns.Add("Fecha", typeof(DateTime));
            resultado.Tabla.Columns.Add("Cliente", typeof(string));
            resultado.Tabla.Columns.Add("Productos", typeof(int));
            resultado.Tabla.Columns.Add("Total", typeof(decimal));
            resultado.Tabla.Columns.Add("Estado", typeof(string));
            foreach (Venta_BE v in ventas.OrderBy(v => v.Fecha))
                resultado.Tabla.Rows.Add(v.NumeroVenta, v.Fecha, v.Cliente.ToString(), v.Detalles.Sum(d => d.Cantidad), v.Total, v.EstadoVenta.Nombre);

            foreach (var grupo in ventas.GroupBy(v => v.Fecha.Date).OrderBy(g => g.Key))
            {
                resultado.Etiquetas.Add(grupo.Key.ToString("dd/MM"));
                resultado.Valores.Add(grupo.Sum(v => v.Total));
            }
            resultado.CantidadResultados = ventas.Count;
            return resultado;
        }
    }
}
