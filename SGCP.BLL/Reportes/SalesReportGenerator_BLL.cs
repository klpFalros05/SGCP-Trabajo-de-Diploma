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
                ventas = new RepositorioVenta_DAL(context).Consultar(filtros.FechaDesde, filtros.FechaHasta, filtros.EstadoVenta);
            return ArmarResultado(ventas, filtros);
        }

        // Arma la tabla y el gráfico a partir de las ventas ya consultadas (se puede probar sin base de datos).
        // Si se filtra por producto o categoría, se muestran las ventas que contienen esos productos y
        // las unidades e importes corresponden solo a esos productos; la columna "Total venta" muestra el total completo.
        public ResultadoReporte_BE ArmarResultado(List<Venta_BE> ventas, FiltroReporte_BE filtros)
        {
            ResultadoReporte_BE resultado = new ResultadoReporte_BE { Titulo = "Reporte de ventas", Tipo = TipoReporte.Ventas, TipoGrafico = TipoGrafico.Barras };
            if (filtros.FiltraPorProductos())
                resultado.Titulo = "Reporte de ventas (importes de los productos filtrados)";
            resultado.Tabla.Columns.Add("Número", typeof(string));
            resultado.Tabla.Columns.Add("Fecha", typeof(DateTime));
            resultado.Tabla.Columns.Add("Cliente", typeof(string));
            resultado.Tabla.Columns.Add("Estado", typeof(string));
            resultado.Tabla.Columns.Add("Unidades", typeof(int));
            resultado.Tabla.Columns.Add("Importe", typeof(decimal));
            resultado.Tabla.Columns.Add("Total venta", typeof(decimal));

            List<DateTime> dias = new List<DateTime>();
            List<decimal> importesPorDia = new List<decimal>();
            foreach (Venta_BE venta in ventas.OrderBy(v => v.Fecha))
            {
                if (!filtros.IncluyeVenta(venta))
                    continue;
                List<DetalleVenta_BE> detalles = venta.Detalles.Where(d => filtros.IncluyeDetalle(d)).ToList();
                int unidades = detalles.Sum(d => d.Cantidad);
                decimal importe = detalles.Sum(d => d.Subtotal);
                resultado.Tabla.Rows.Add(venta.NumeroVenta, venta.Fecha, venta.Cliente.ToString(), venta.EstadoVenta.Nombre, unidades, importe, venta.Total);

                // Acumula el importe del día para el gráfico
                int posicion = dias.IndexOf(venta.Fecha.Date);
                if (posicion == -1)
                {
                    dias.Add(venta.Fecha.Date);
                    importesPorDia.Add(importe);
                }
                else
                    importesPorDia[posicion] += importe;
            }
            for (int i = 0; i < dias.Count; i++)
            {
                resultado.Etiquetas.Add(dias[i].ToString("dd/MM"));
                resultado.Valores.Add(importesPorDia[i]);
            }
            resultado.CantidadResultados = resultado.Tabla.Rows.Count;
            return resultado;
        }
    }
}
