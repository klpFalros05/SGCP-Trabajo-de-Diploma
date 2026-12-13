using SGCP.BE;

namespace SGCP.DAL
{
    public class RepositorioCategoria_DAL
    {
        private SGCPDbContext context;

        public RepositorioCategoria_DAL(SGCPDbContext context)
        {
            this.context = context;
        }

        public List<Categoria_BE> Listar()
        {
            return context.Categorias.OrderBy(c => c.Nombre).ToList();
        }

        public Categoria_BE ObtenerPorId(int id)
        {
            return context.Categorias.FirstOrDefault(c => c.Id == id);
        }

        public bool ExisteCodigo(string codigo, int idExcluir)
        {
            return context.Categorias.Any(c => c.Codigo == codigo && c.Id != idExcluir);
        }

        public bool TieneProductos(int idCategoria)
        {
            return context.Productos.Any(p => p.Categoria.Id == idCategoria);
        }

        public void Agregar(Categoria_BE categoria)
        {
            context.Categorias.Add(categoria);
        }

        public void Eliminar(Categoria_BE categoria)
        {
            context.Categorias.Remove(categoria);
        }

        public void Guardar()
        {
            context.SaveChanges();
        }
    }
}
