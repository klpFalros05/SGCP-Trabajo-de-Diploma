using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class PaymentsReportGenerator_BLL : IReportGenerator_BLL
    {
        public ResultadoReporte_BE Generate(FiltroReporte_BE filtros)
        {
            List<Venta_BE> ventas;
            using (SGCPDbContext context = new SGCPDbContext())
                ventas = new RepositorioVenta_DAL(context).Consultar(filtros.FechaDesde, filtros.FechaHasta, null);

            ResultadoReporte_BE resultado = new ResultadoReporte_BE { Titulo = "Compras, pagos y saldos pendientes", Tipo = TipoReporte.ComprasPagosYSaldos, TipoGrafico = TipoGrafico.Barras };
            resultado.Tabla.Columns.Add("Cliente", typeof(string));
            resultado.Tabla.Columns.Add("Compras", typeof(int));
            resultado.Tabla.Columns.Add("Total comprado", typeof(decimal));
            resultado.Tabla.Columns.Add("Total pagado", typeof(decimal));
            resultado.Tabla.Columns.Add("Saldo pendiente", typeof(decimal));

            foreach (var grupo in ventas.GroupBy(v => v.Cliente.ToString()).OrderBy(g => g.Key))
                resultado.Tabla.Rows.Add(grupo.Key, grupo.Count(), grupo.Sum(v => v.Total), grupo.Sum(v => v.ImporteAbonado), grupo.Sum(v => v.SaldoPendiente));

            resultado.Etiquetas.Add("Comprado");
            resultado.Valores.Add(ventas.Sum(v => v.Total));
            resultado.Etiquetas.Add("Pagado");
            resultado.Valores.Add(ventas.Sum(v => v.ImporteAbonado));
            resultado.Etiquetas.Add("Pendiente");
            resultado.Valores.Add(ventas.Sum(v => v.SaldoPendiente));
            resultado.CantidadResultados = ventas.Count;
            return resultado;
        }
    }
}
