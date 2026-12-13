using Microsoft.EntityFrameworkCore;
using SGCP.BE;

namespace SGCP.DAL
{
    public class RepositorioProducto_DAL
    {
        private SGCPDbContext context;

        public RepositorioProducto_DAL(SGCPDbContext context)
        {
            this.context = context;
        }

        private IQueryable<Producto_BE> ConsultaBase()
        {
            return context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.EstadoProducto)
                .Include(p => p.Stock);
        }

        public List<Producto_BE> Listar(string texto)
        {
            IQueryable<Producto_BE> consulta = ConsultaBase();
            if (!string.IsNullOrWhiteSpace(texto))
                consulta = consulta.Where(p => p.Nombre.Contains(texto) || p.Codigo.Contains(texto));
            return consulta.OrderBy(p => p.Nombre).ToList();
        }

        public List<Producto_BE> ListarActivos()
        {
            return ConsultaBase().Where(p => p.EstadoProducto.Codigo == "ACTIVO").OrderBy(p => p.Nombre).ToList();
        }

        public List<Producto_BE> BuscarDisponibles(string texto, Categoria_BE categoria)
        {
            IQueryable<Producto_BE> consulta = ConsultaBase().Where(p => p.EstadoProducto.Codigo == "ACTIVO" && p.Stock.CantidadDisponible > 0);
            if (!string.IsNullOrWhiteSpace(texto))
                consulta = consulta.Where(p => p.Nombre.Contains(texto) || p.Descripcion.Contains(texto));
            if (categoria != null)
                consulta = consulta.Where(p => p.Categoria.Id == categoria.Id);
            return consulta.OrderBy(p => p.Nombre).ToList();
        }

        public List<Producto_BE> ListarBajoStock(Categoria_BE categoria)
        {
            IQueryable<Producto_BE> consulta = ConsultaBase().Where(p => p.EstadoProducto.Codigo == "ACTIVO" && p.Stock.CantidadDisponible <= p.Stock.StockMinimo);
            if (categoria != null)
                consulta = consulta.Where(p => p.Categoria.Id == categoria.Id);
            return consulta.OrderBy(p => p.Stock.CantidadDisponible).ToList();
        }

        public Producto_BE ObtenerPorId(int id)
        {
            return ConsultaBase().FirstOrDefault(p => p.Id == id);
        }

        public bool ExisteCodigo(string codigo, int idExcluir)
        {
            return context.Productos.Any(p => p.Codigo == codigo && p.Id != idExcluir);
        }

        public List<Categoria_BE> ListarCategorias()
        {
            return context.Categorias.OrderBy(c => c.Nombre).ToList();
        }

        public Categoria_BE ObtenerCategoria(int id)
        {
            return context.Categorias.FirstOrDefault(c => c.Id == id);
        }

        public EstadoProducto_BE ObtenerEstado(string codigo)
        {
            return context.EstadosProducto.FirstOrDefault(e => e.Codigo == codigo);
        }

        public void Agregar(Producto_BE producto)
        {
            context.Productos.Add(producto);
        }

        public void Guardar()
        {
            context.SaveChanges();
        }

        public ResultadoGuardado GuardarControlado()
        {
            return context.GuardarControlado();
        }
    }
}
