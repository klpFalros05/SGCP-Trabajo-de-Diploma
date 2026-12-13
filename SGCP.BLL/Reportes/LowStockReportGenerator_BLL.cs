using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class LowStockReportGenerator_BLL : IReportGenerator_BLL
    {
        public ResultadoReporte_BE Generate(FiltroReporte_BE filtros)
        {
            List<Producto_BE> productos;
            using (SGCPDbContext context = new SGCPDbContext())
                productos = new RepositorioProducto_DAL(context).ListarBajoStock(filtros.Categoria);

            ResultadoReporte_BE resultado = new ResultadoReporte_BE { Titulo = "Productos con bajo stock", Tipo = TipoReporte.ProductosBajoStock, TipoGrafico = TipoGrafico.Barras };
            resultado.Tabla.Columns.Add("Código", typeof(string));
            resultado.Tabla.Columns.Add("Producto", typeof(string));
            resultado.Tabla.Columns.Add("Categoría", typeof(string));
            resultado.Tabla.Columns.Add("Disponible", typeof(int));
            resultado.Tabla.Columns.Add("Stock mínimo", typeof(int));
            foreach (Producto_BE p in productos)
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
