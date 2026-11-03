using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class LowStockReportGenerator : IReportGenerator
    {
        public ResultadoReporte Generate(FiltroReporte filtros)
        {
            List<Producto> productos;
            using (SGCPDbContext context = new SGCPDbContext())
                productos = new RepositorioProducto_DAL(context).ListarBajoStock(filtros.Categoria);

            ResultadoReporte resultado = new ResultadoReporte { Titulo = "Productos con bajo stock", Tipo = TipoReporte.ProductosBajoStock, TipoGrafico = TipoGrafico.Barras };
            resultado.Tabla.Columns.Add("Código", typeof(string));
            resultado.Tabla.Columns.Add("Producto", typeof(string));
            resultado.Tabla.Columns.Add("Categoría", typeof(string));
            resultado.Tabla.Columns.Add("Disponible", typeof(int));
            resultado.Tabla.Columns.Add("Stock mínimo", typeof(int));
            foreach (Producto p in productos)
            {
                resultado.Tabla.Rows.Add(p.Codigo, p.Nombre, p.Categoria.Nombre, p.Stock.CantidadDisponible, p.Stock.StockMinimo);
                resultado.Etiquetas.Add(p.Nombre);
                resultado.Valores.Add(p.Stock.CantidadDisponible);
            }
            resultado.CantidadResultados = productos.Count;
            return resultado;
        }
    }
}
