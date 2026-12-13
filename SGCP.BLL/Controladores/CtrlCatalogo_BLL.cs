using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlCatalogo_BLL
    {
        public List<Categoria_BE> ListarCategorias()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioProducto_DAL(context).ListarCategorias();
        }

        public List<Producto_BE> BuscarProductos(string texto, Categoria_BE categoria)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioProducto_DAL(context).BuscarDisponibles(texto, categoria);
        }

        public Producto_BE ObtenerProducto(int id)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioProducto_DAL(context).ObtenerPorId(id);
        }
    }
}
