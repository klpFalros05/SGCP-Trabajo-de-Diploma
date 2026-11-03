using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class PurchasesBySupplierReportGenerator : IReportGenerator
    {
        public ResultadoReporte Generate(FiltroReporte filtros)
        {
            List<OrdenCompra> ordenes;
            using (SGCPDbContext context = new SGCPDbContext())
                ordenes = new RepositorioOrdenCompra_DAL(context).Consultar(null, null, filtros.FechaDesde, filtros.FechaHasta);

            ResultadoReporte resultado = new ResultadoReporte { Titulo = "Compras por proveedor", Tipo = TipoReporte.ComprasPorProveedor, TipoGrafico = TipoGrafico.Barras };
            resultado.Tabla.Columns.Add("Proveedor", typeof(string));
            resultado.Tabla.Columns.Add("Órdenes", typeof(int));
            resultado.Tabla.Columns.Add("Unidades solicitadas", typeof(int));
            resultado.Tabla.Columns.Add("Unidades recibidas", typeof(int));
            resultado.Tabla.Columns.Add("Monto total", typeof(decimal));

            foreach (var grupo in ordenes.GroupBy(o => o.Proveedor.RazonSocial).OrderByDescending(g => g.Sum(o => o.Total)))
            {
                decimal total = grupo.Sum(o => o.Total);
                resultado.Tabla.Rows.Add(grupo.Key, grupo.Count(),
                    grupo.Sum(o => o.Items.Sum(i => i.CantidadSolicitada)),
                    grupo.Sum(o => o.Items.Sum(i => i.CantidadRecibidaAcumulada)), total);
                resultado.Etiquetas.Add(grupo.Key);
                resultado.Valores.Add(total);
            }
            resultado.CantidadResultados = resultado.Tabla.Rows.Count;
            return resultado;
        }
    }
}
